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
    /// The fleet of replacement vehicles. Employees manage the fleet of their workshop; clients browse the fleet of
    /// active workshops (available and busy vehicles).
    /// </summary>
    public class ReplacementVehicleService
        : BaseCRUDService<ReplacementVehicle, ReplacementVehicleResponse, ReplacementVehicleSearch, ReplacementVehicleInsertRequest, ReplacementVehicleUpdateRequest>,
          IReplacementVehicleService
    {
        private readonly IAuthenticatedUserAccessor _currentUser;

        // Workshop of the employee, read in BeforeInsertAsync and given to the new vehicle.
        private int? _workshopId;

        public ReplacementVehicleService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<ReplacementVehicleInsertRequest> insertValidator,
            IValidator<ReplacementVehicleUpdateRequest> updateValidator,
            IAuthenticatedUserAccessor currentUser)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
            _currentUser = currentUser;
        }

        private bool IsClient => _currentUser.IsInRole(RoleNames.Client);

        protected override async Task<IQueryable<ReplacementVehicle>> IncludeRelatedEntitiesAsync(ReplacementVehicleSearch? search, IQueryable<ReplacementVehicle> query)
        {
            if (IsClient)
            {
                query = query.Where(v => v.Workshop.IsActive);
                if (search?.WorkshopId.HasValue == true)
                {
                    query = query.Where(v => v.WorkshopId == search.WorkshopId.Value);
                }
            }
            else
            {
                var workshopId = await _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
                query = query.Where(v => v.WorkshopId == workshopId);
            }

            return query
                .Include(v => v.Workshop)
                .Include(v => v.VehicleBrand)
                .Include(v => v.FuelType)
                .Include(v => v.Reservations);
        }

        protected override IEnumerable<ReplacementVehicle> ApplyFilters(IEnumerable<ReplacementVehicle> query, ReplacementVehicleSearch? search)
        {
            if (!string.IsNullOrWhiteSpace(search?.Text))
            {
                var text = search.Text.Trim();
                query = query.Where(v => v.Model.Contains(text, StringComparison.OrdinalIgnoreCase)
                                      || v.VehicleBrand.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                                      || v.LicensePlate.Contains(text, StringComparison.OrdinalIgnoreCase));
            }

            if (search?.IsAvailable.HasValue == true)
            {
                query = query.Where(v => ReplacementAvailability.IsAvailableToday(v.Reservations) == search.IsAvailable.Value);
            }

            return query.OrderBy(v => v.VehicleBrand.Name).ThenBy(v => v.Model);
        }

        protected override async Task BeforeInsertAsync(ReplacementVehicleInsertRequest request)
        {
            request.Model = request.Model.Trim();
            request.LicensePlate = LicensePlates.Normalize(request.LicensePlate);
            await EnsureReferencesExistAsync(request.VehicleBrandId, request.FuelTypeId);
            await EnsurePlateIsUniqueAsync(request.LicensePlate, null);
            _workshopId = await _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
        }

        protected override ReplacementVehicle MapInsertRequestToEntity(ReplacementVehicleInsertRequest request)
        {
            var vehicle = base.MapInsertRequestToEntity(request);
            vehicle.WorkshopId = _workshopId ?? throw new UnauthorizedAccessException();
            return vehicle;
        }

        protected override async Task BeforeUpdateAsync(ReplacementVehicleUpdateRequest request, ReplacementVehicle entity)
        {
            await EnsureCurrentWorkshopOwnsAsync(entity);
            request.Model = request.Model.Trim();
            request.LicensePlate = LicensePlates.Normalize(request.LicensePlate);
            await EnsureReferencesExistAsync(request.VehicleBrandId, request.FuelTypeId);
            await EnsurePlateIsUniqueAsync(request.LicensePlate, entity.Id);
        }

        protected override async Task BeforeDeleteAsync(ReplacementVehicle entity)
        {
            await EnsureCurrentWorkshopOwnsAsync(entity);
            if (await _dbContext.ReplacementVehicleReservations.AnyAsync(r => r.ReplacementVehicleId == entity.Id))
            {
                throw new ClientException(Messages.ReplacementVehicleHasReservations(entity.LicensePlate));
            }
        }

        /// <summary>A vehicle of another workshop is reported as not found.</summary>
        private async Task EnsureCurrentWorkshopOwnsAsync(ReplacementVehicle entity)
        {
            if (entity.WorkshopId != await _dbContext.GetCurrentWorkshopIdAsync(_currentUser))
            {
                throw new KeyNotFoundException(Messages.RecordNotFound(entity.Id));
            }
        }

        private async Task EnsureReferencesExistAsync(int brandId, int fuelTypeId)
        {
            var failures = new List<ValidationFailure>();

            if (!await _dbContext.VehicleBrands.AnyAsync(b => b.Id == brandId))
            {
                failures.Add(new ValidationFailure(nameof(ReplacementVehicleInsertRequest.VehicleBrandId), Messages.SelectedVehicleBrandNotFound));
            }

            if (!await _dbContext.FuelTypes.AnyAsync(f => f.Id == fuelTypeId))
            {
                failures.Add(new ValidationFailure(nameof(ReplacementVehicleInsertRequest.FuelTypeId), Messages.SelectedFuelTypeNotFound));
            }

            if (failures.Count > 0)
            {
                throw new ValidationException(failures);
            }
        }

        private async Task EnsurePlateIsUniqueAsync(string plate, int? currentId)
        {
            if (await _dbContext.ReplacementVehicles.AnyAsync(v => v.LicensePlate == plate && v.Id != currentId))
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(ReplacementVehicleInsertRequest.LicensePlate), Messages.LicensePlateAlreadyExists(plate))
                });
            }
        }
    }
}
