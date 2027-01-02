using ChangeOil.Common.Services.CryptoService;
using ChangeOil.Model.Access;
using ChangeOil.Model.Exceptions;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
using ChangeOil.Services.Geo;
using ChangeOil.Services.Resources;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    /// <summary>
    /// Workshops are managed by the platform administrator. A new workshop is created together with the account
    /// of its employee (role Workshop). Workshops are never deleted, only deactivated, because appointments,
    /// repairs and reviews are linked to them. Only the administrator sees inactive workshops.
    /// </summary>
    public class WorkshopService
        : BaseCRUDService<Workshop, WorkshopResponse, WorkshopSearch, WorkshopInsertRequest, WorkshopUpdateRequest>,
          IWorkshopService
    {
        private readonly ICryptoService _cryptoService;
        private readonly IAuthenticatedUserAccessor _currentUser;
        private readonly IRoadDistanceClient _roadDistance;

        public WorkshopService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<WorkshopInsertRequest> insertValidator,
            IValidator<WorkshopUpdateRequest> updateValidator,
            ICryptoService cryptoService,
            IAuthenticatedUserAccessor currentUser,
            IRoadDistanceClient roadDistance)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
            _cryptoService = cryptoService;
            _currentUser = currentUser;
            _roadDistance = roadDistance;
        }

        protected override Task<IQueryable<Workshop>> IncludeRelatedEntitiesAsync(WorkshopSearch? search, IQueryable<Workshop> query)
        {
            if (!_currentUser.IsInRole(RoleNames.Admin))
            {
                query = query.Where(w => w.IsActive);
            }

            return Task.FromResult<IQueryable<Workshop>>(query
                .Include(w => w.City)
                .Include(w => w.WorkshopTags).ThenInclude(wt => wt.Tag)
                .Include(w => w.WorkshopServiceCategories).ThenInclude(ws => ws.ServiceCategory)
                .Include(w => w.Reviews));
        }

        public override async Task<PageResult<WorkshopResponse>> GetAllAsync(WorkshopSearch? search = null)
        {
            var result = await base.GetAllAsync(search);

            if (!TryGetPosition(search, out var latitude, out var longitude) || result.Items.Count == 0)
            {
                return result;
            }

            // Distance by road; a straight line only when the routing service is not available or finds no road.
            var road = await _roadDistance.GetKilometresAsync(
                new GeoPoint(latitude, longitude),
                result.Items.Select(w => new GeoPoint(w.Latitude, w.Longitude)).ToList());

            for (var i = 0; i < result.Items.Count; i++)
            {
                var workshop = result.Items[i];
                var km = road?[i] ?? GeoDistance.Kilometres(latitude, longitude, workshop.Latitude, workshop.Longitude);
                workshop.DistanceKm = Math.Round(km, 1);
            }

            // The page was ordered by straight line; the road can change who is nearest.
            result.Items = result.Items.OrderBy(w => w.DistanceKm).ToList();
            return result;
        }

        /// <summary>A position is used only when both coordinates are given and valid.</summary>
        private static bool TryGetPosition(WorkshopSearch? search, out double latitude, out double longitude)
        {
            latitude = search?.Latitude ?? 0;
            longitude = search?.Longitude ?? 0;
            return search?.Latitude.HasValue == true && search.Longitude.HasValue
                && latitude is >= -90 and <= 90 && longitude is >= -180 and <= 180;
        }

        protected override IEnumerable<Workshop> ApplyFilters(IEnumerable<Workshop> query, WorkshopSearch? search)
        {
            if (!string.IsNullOrWhiteSpace(search?.Text))
            {
                var text = search.Text.Trim();
                query = query.Where(w => w.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                                      || w.City.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                                      || w.Address.Contains(text, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(search?.Name))
            {
                query = query.Where(w => w.Name.Contains(search.Name.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            if (search?.CityId.HasValue == true)
            {
                query = query.Where(w => w.CityId == search.CityId.Value);
            }

            if (search?.TagId.HasValue == true)
            {
                query = query.Where(w => w.WorkshopTags.Any(wt => wt.TagId == search.TagId.Value));
            }

            if (search?.ServiceCategoryId.HasValue == true)
            {
                query = query.Where(w => w.WorkshopServiceCategories.Any(ws => ws.ServiceCategoryId == search.ServiceCategoryId.Value));
            }

            if (search?.IsActive.HasValue == true)
            {
                query = query.Where(w => w.IsActive == search.IsActive.Value);
            }

            if (TryGetPosition(search, out var latitude, out var longitude))
            {
                return query.OrderBy(w => GeoDistance.Kilometres(latitude, longitude, w.Latitude, w.Longitude));
            }

            return query.OrderBy(w => w.Name);
        }

        protected override async Task BeforeInsertAsync(WorkshopInsertRequest request)
        {
            request.Name = request.Name.Trim();
            request.Address = request.Address.Trim();
            await EnsureReferencesExistAsync(request.CityId, request.TagIds, request.ServiceCategoryIds);
            await EnsureNameIsUniqueAsync(request.Name, request.CityId, null);

            var employee = request.Employee;
            employee.Username = employee.Username.Trim();
            employee.Email = employee.Email.Trim();

            var failures = new List<ValidationFailure>();
            if (await _dbContext.Users.AnyAsync(u => u.Username == employee.Username))
            {
                failures.Add(new ValidationFailure("Employee.Username", Messages.UsernameTaken(employee.Username)));
            }
            if (await _dbContext.Users.AnyAsync(u => u.Email == employee.Email))
            {
                failures.Add(new ValidationFailure("Employee.Email", Messages.EmailInUse(employee.Email)));
            }
            if (failures.Count > 0)
            {
                throw new ValidationException(failures);
            }
        }

        protected override Workshop MapInsertRequestToEntity(WorkshopInsertRequest request)
        {
            var workshop = base.MapInsertRequestToEntity(request);
            workshop.IsActive = true;

            foreach (var tagId in request.TagIds.Distinct())
            {
                workshop.WorkshopTags.Add(new WorkshopTag { TagId = tagId });
            }

            foreach (var serviceCategoryId in request.ServiceCategoryIds.Distinct())
            {
                workshop.WorkshopServiceCategories.Add(new WorkshopServiceCategory { ServiceCategoryId = serviceCategoryId });
            }

            // The employee account is saved in the same SaveChanges call, so the workshop and the account
            // are created together or not at all.
            var employee = request.Employee;
            var salt = _cryptoService.GenerateSalt();
            var workshopRoleId = _dbContext.Roles.Where(r => r.Name == RoleNames.Workshop).Select(r => r.Id).First();
            var user = new User
            {
                FirstName = employee.FirstName.Trim(),
                LastName = employee.LastName.Trim(),
                Username = employee.Username,
                Email = employee.Email,
                PasswordSalt = salt,
                PasswordHash = _cryptoService.GenerateHash(employee.Password, salt),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            user.UserRoles.Add(new UserRole { RoleId = workshopRoleId, DateAssigned = DateTime.UtcNow });
            workshop.Administrators.Add(user);

            return workshop;
        }

        protected override async Task BeforeUpdateAsync(WorkshopUpdateRequest request, Workshop entity)
        {
            request.Name = request.Name.Trim();
            request.Address = request.Address.Trim();
            await EnsureReferencesExistAsync(request.CityId, request.TagIds, request.ServiceCategoryIds);
            await EnsureNameIsUniqueAsync(request.Name, request.CityId, entity.Id);

            // The current tags and services are needed to replace them with the selected ones.
            await _dbContext.Entry(entity).Collection(w => w.WorkshopTags).LoadAsync();
            await _dbContext.Entry(entity).Collection(w => w.WorkshopServiceCategories).LoadAsync();
        }

        protected override void MapUpdateRequestToEntity(WorkshopUpdateRequest request, Workshop entity)
        {
            base.MapUpdateRequestToEntity(request, entity);

            var selected = request.TagIds.Distinct().ToHashSet();
            foreach (var removed in entity.WorkshopTags.Where(wt => !selected.Contains(wt.TagId)).ToList())
            {
                entity.WorkshopTags.Remove(removed);
            }
            foreach (var tagId in selected.Where(id => entity.WorkshopTags.All(wt => wt.TagId != id)))
            {
                entity.WorkshopTags.Add(new WorkshopTag { WorkshopId = entity.Id, TagId = tagId });
            }

            var selectedServices = request.ServiceCategoryIds.Distinct().ToHashSet();
            foreach (var removed in entity.WorkshopServiceCategories.Where(ws => !selectedServices.Contains(ws.ServiceCategoryId)).ToList())
            {
                entity.WorkshopServiceCategories.Remove(removed);
            }
            foreach (var serviceCategoryId in selectedServices.Where(id => entity.WorkshopServiceCategories.All(ws => ws.ServiceCategoryId != id)))
            {
                entity.WorkshopServiceCategories.Add(new WorkshopServiceCategory { WorkshopId = entity.Id, ServiceCategoryId = serviceCategoryId });
            }
        }

        protected override Task BeforeDeleteAsync(Workshop entity)
        {
            throw new ClientException(Messages.WorkshopCannotBeDeleted);
        }

        private async Task EnsureReferencesExistAsync(int cityId, List<int> tagIds, List<int> serviceCategoryIds)
        {
            var failures = new List<ValidationFailure>();

            if (!await _dbContext.Cities.AnyAsync(c => c.Id == cityId))
            {
                failures.Add(new ValidationFailure(nameof(WorkshopInsertRequest.CityId), Messages.SelectedCityNotFound));
            }

            var distinctTagIds = tagIds.Distinct().ToList();
            if (await _dbContext.Tags.CountAsync(t => distinctTagIds.Contains(t.Id)) != distinctTagIds.Count)
            {
                failures.Add(new ValidationFailure(nameof(WorkshopInsertRequest.TagIds), Messages.SelectedTagNotFound));
            }

            var distinctServiceIds = serviceCategoryIds.Distinct().ToList();
            if (await _dbContext.ServiceCategories.CountAsync(c => distinctServiceIds.Contains(c.Id)) != distinctServiceIds.Count)
            {
                failures.Add(new ValidationFailure(nameof(WorkshopInsertRequest.ServiceCategoryIds), Messages.SelectedServiceNotFound));
            }

            if (failures.Count > 0)
            {
                throw new ValidationException(failures);
            }
        }

        private async Task EnsureNameIsUniqueAsync(string name, int cityId, int? currentId)
        {
            if (await _dbContext.Workshops.AnyAsync(w => w.Name == name && w.CityId == cityId && w.Id != currentId))
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(WorkshopInsertRequest.Name), Messages.WorkshopAlreadyExists(name))
                });
            }
        }
    }
}
