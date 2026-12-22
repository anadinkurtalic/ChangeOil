using ChangeOil.Common.Services.CryptoService;
using ChangeOil.Model.Access;
using ChangeOil.Model.Exceptions;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    public class UserService : BaseCRUDService<User, UserResponse, UserSearch, UserInsertRequest, UserUpdateRequest>, IUserService
    {
        private readonly ICryptoService _cryptoService;

        public UserService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<UserInsertRequest> insertValidator,
            IValidator<UserUpdateRequest> updateValidator,
            ICryptoService cryptoService)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
            _cryptoService = cryptoService;
        }

        protected override IEnumerable<User> ApplyFilters(IEnumerable<User> query, UserSearch? search)
        {
            if (search == null)
            {
                return query;
            }

            if (!string.IsNullOrWhiteSpace(search.Email))
            {
                query = query.Where(u => u.Email.Contains(search.Email, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(search.Username))
            {
                query = query.Where(u => u.Username.Contains(search.Username, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(search.Name))
            {
                query = query.Where(u => u.FirstName.Contains(search.Name, StringComparison.OrdinalIgnoreCase)
                                      || u.LastName.Contains(search.Name, StringComparison.OrdinalIgnoreCase));
            }

            if (search.IsActive.HasValue)
            {
                query = query.Where(u => u.IsActive == search.IsActive.Value);
            }

            return query;
        }

        protected override Task<IQueryable<User>> IncludeRelatedEntitiesAsync(UserSearch? search, IQueryable<User> query)
        {
            return Task.FromResult<IQueryable<User>>(query.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).Include(u => u.Workshop));
        }

        protected override User MapInsertRequestToEntity(UserInsertRequest request)
        {
            var entity = base.MapInsertRequestToEntity(request);

            entity.PasswordSalt = _cryptoService.GenerateSalt();
            entity.PasswordHash = _cryptoService.GenerateHash(request.Password, entity.PasswordSalt);

            return entity;
        }

        public override async Task<UserResponse> InsertAsync(UserInsertRequest request)
        {
            await _insertValidator.ValidateAndThrowAsync(request);

            if (await _dbContext.Users.AnyAsync(u => u.Email == request.Email))
            {
                throw new ClientException($"Email address '{request.Email}' is already in use.");
            }

            if (await _dbContext.Users.AnyAsync(u => u.Username == request.Username))
            {
                throw new ClientException($"Username '{request.Username}' is already taken.");
            }

            var clientRole = await _dbContext.Roles.FirstAsync(r => r.Name == RoleNames.Client);

            var entity = MapInsertRequestToEntity(request);
            entity.CreatedAt = DateTime.UtcNow;
            entity.UserRoles.Add(new UserRole { Role = clientRole, DateAssigned = DateTime.UtcNow });

            _dbContext.Users.Add(entity);
            await _dbContext.SaveChangesAsync();

            var response = _mapper.Map<UserResponse>(entity);
            response.Role = clientRole.Name;
            return response;
        }

        public override async Task<UserResponse> UpdateAsync(int id, UserUpdateRequest request)
        {
            await _updateValidator.ValidateAndThrowAsync(request);

            var entity = await _dbContext.Users.FindAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"User with Id {id} was not found.");
            }

            if (await _dbContext.Users.AnyAsync(u => u.Email == request.Email && u.Id != id))
            {
                throw new ClientException($"Email address '{request.Email}' is already in use.");
            }

            if (await _dbContext.Users.AnyAsync(u => u.Username == request.Username && u.Id != id))
            {
                throw new ClientException($"Username '{request.Username}' is already taken.");
            }

            MapUpdateRequestToEntity(request, entity);
            entity.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            return (await GetWithRoleByIdAsync(id))!;
        }

        public override async Task DeleteAsync(int id)
        {
            var entity = await _dbContext.Users.FindAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"User with Id {id} was not found.");
            }

            _dbContext.Users.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<UserSensitiveResponse?> GetByUsernameAsync(string username)
        {
            var user = await _dbContext.Users
                .AsNoTracking()
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .Include(u => u.Workshop)
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                return null;
            }

            var response = _mapper.Map<UserSensitiveResponse>(user);
            response.Role = user.UserRoles.FirstOrDefault()?.Role.Name ?? string.Empty;
            return response;
        }

        public async Task<UserResponse?> GetWithRoleByIdAsync(int id)
        {
            var user = await _dbContext.Users
                .AsNoTracking()
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .Include(u => u.Workshop)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return null;
            }

            var response = _mapper.Map<UserResponse>(user);
            response.Role = user.UserRoles.FirstOrDefault()?.Role.Name ?? string.Empty;
            return response;
        }

        public override async Task<UserResponse> GetByIdAsync(int id)
        {
            return await GetWithRoleByIdAsync(id)
                ?? throw new KeyNotFoundException($"User with Id {id} was not found.");
        }

        public async Task ChangePasswordAsync(UserPasswordChangeRequest request)
        {
            var user = await _dbContext.Users.FindAsync(request.Id)
                ?? throw new KeyNotFoundException($"User with Id {request.Id} was not found.");

            if (!_cryptoService.Verify(user.PasswordHash, user.PasswordSalt, request.Password))
            {
                throw new ClientException("The current password is incorrect.");
            }

            if (request.NewPassword != request.ConfirmNewPassword)
            {
                throw new ClientException("The password confirmation does not match the new password.");
            }

            if (request.NewPassword.Length < 6)
            {
                throw new ClientException("The new password must be at least 6 characters long.");
            }

            user.PasswordSalt = _cryptoService.GenerateSalt();
            user.PasswordHash = _cryptoService.GenerateHash(request.NewPassword, user.PasswordSalt);
            user.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
        }
    }
}
