using ChangeOil.Model.Access;
using ChangeOil.Model.Exceptions;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
using ChangeOil.Services.Resources;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    /// <summary>
    /// Client vehicles. A client only sees and changes their own vehicles; the owner is taken from the token.
    /// A vehicle of another client is reported as not found, so its existence is not revealed.
    /// </summary>
    public class VehicleService
        : BaseCRUDService<Vehicle, VehicleResponse, VehicleSearch, VehicleInsertRequest, VehicleUpdateRequest>,
          IVehicleService
    {
        private readonly IAuthenticatedUserAccessor _currentUser;

        public VehicleService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<VehicleInsertRequest> insertValidator,
            IValidator<VehicleUpdateRequest> updateValidator,
            IAuthenticatedUserAccessor currentUser)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
            _currentUser = currentUser;
        }

        private bool IsClient => _currentUser.IsInRole(RoleNames.Client);

        protected override Task<IQueryable<Vehicle>> IncludeRelatedEntitiesAsync(VehicleSearch? search, IQueryable<Vehicle> query)
        {
            if (IsClient)
            {
                var userId = _currentUser.GetUserId();
                query = query.Where(v => v.OwnerId == userId);
            }

            return Task.FromResult<IQueryable<Vehicle>>(query
                .Include(v => v.Owner)
                .Include(v => v.VehicleBrand)
                .Include(v => v.FuelType));
        }

        protected override IEnumerable<Vehicle> ApplyFilters(IEnumerable<Vehicle> query, VehicleSearch? search)
        {
            if (!string.IsNullOrWhiteSpace(search?.Text))
            {
                var text = search.Text.Trim();
                query = query.Where(v => v.Model.Contains(text, StringComparison.OrdinalIgnoreCase)
                                      || v.VehicleBrand.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                                      || v.LicensePlate.Contains(text, StringComparison.OrdinalIgnoreCase));
            }

            if (!IsClient && search?.OwnerId.HasValue == true)
            {
                query = query.Where(v => v.OwnerId == search.OwnerId.Value);
            }

            return query.OrderBy(v => v.VehicleBrand.Name).ThenBy(v => v.Model);
        }

        protected override async Task BeforeInsertAsync(VehicleInsertRequest request)
        {
            request.Model = request.Model.Trim();
            request.LicensePlate = NormalizePlate(request.LicensePlate);
            await EnsureReferencesExistAsync(request.VehicleBrandId, request.FuelTypeId);
            await EnsurePlateIsUniqueAsync(request.LicensePlate, null);
        }

        protected override Vehicle MapInsertRequestToEntity(VehicleInsertRequest request)
        {
            var vehicle = base.MapInsertRequestToEntity(request);
            vehicle.OwnerId = _currentUser.GetUserId() ?? throw new UnauthorizedAccessException();
            return vehicle;
        }

        protected override async Task BeforeUpdateAsync(VehicleUpdateRequest request, Vehicle entity)
        {
            EnsureOwnedByCurrentUser(entity);
            request.Model = request.Model.Trim();
            request.LicensePlate = NormalizePlate(request.LicensePlate);
            await EnsureReferencesExistAsync(request.VehicleBrandId, request.FuelTypeId);
            await EnsurePlateIsUniqueAsync(request.LicensePlate, entity.Id);
        }

        protected override async Task BeforeDeleteAsync(Vehicle entity)
        {
            EnsureOwnedByCurrentUser(entity);
            if (await _dbContext.Appointments.AnyAsync(a => a.VehicleId == entity.Id))
            {
                throw new ClientException(Messages.VehicleHasAppointments(entity.LicensePlate));
            }
        }

        /// <summary>"a12 - b  345" becomes "A12-B-345" so the same plate cannot be saved twice in different forms.</summary>
        private static string NormalizePlate(string plate)
        {
            var parts = plate.Trim().ToUpperInvariant()
                .Split(new[] { ' ', '-' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join("-", parts);
        }

        private void EnsureOwnedByCurrentUser(Vehicle entity)
        {
            if (entity.OwnerId != _currentUser.GetUserId())
            {
                throw new KeyNotFoundException(Messages.RecordNotFound(entity.Id));
            }
        }

        private async Task EnsureReferencesExistAsync(int brandId, int fuelTypeId)
        {
            var failures = new List<ValidationFailure>();

            if (!await _dbContext.VehicleBrands.AnyAsync(b => b.Id == brandId))
            {
                failures.Add(new ValidationFailure(nameof(VehicleInsertRequest.VehicleBrandId), Messages.SelectedVehicleBrandNotFound));
            }

            if (!await _dbContext.FuelTypes.AnyAsync(f => f.Id == fuelTypeId))
            {
                failures.Add(new ValidationFailure(nameof(VehicleInsertRequest.FuelTypeId), Messages.SelectedFuelTypeNotFound));
            }

            if (failures.Count > 0)
            {
                throw new ValidationException(failures);
            }
        }

        private async Task EnsurePlateIsUniqueAsync(string plate, int? currentId)
        {
            if (await _dbContext.Vehicles.AnyAsync(v => v.LicensePlate == plate && v.Id != currentId))
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(VehicleInsertRequest.LicensePlate), Messages.LicensePlateAlreadyExists(plate))
                });
            }
        }
    }
}
