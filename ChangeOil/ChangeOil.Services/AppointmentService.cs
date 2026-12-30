using ChangeOil.Model.Access;
using ChangeOil.Model.Enums;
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
    /// Appointments. A client sees and books only their own appointments; a workshop employee sees and manages
    /// only the appointments of their workshop. Every appointment takes a one-hour slot within the working hours;
    /// workshops do not work on Sundays.
    /// </summary>
    public class AppointmentService
        : BaseCRUDService<Appointment, AppointmentResponse, AppointmentSearch, AppointmentInsertRequest, AppointmentUpdateRequest>,
          IAppointmentService
    {
        private static readonly TimeSpan SlotLength = TimeSpan.FromHours(1);

        private static readonly AppointmentStatus[] ActiveStatuses = { AppointmentStatus.Pending, AppointmentStatus.Approved };

        private readonly IAuthenticatedUserAccessor _currentUser;

        public AppointmentService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<AppointmentInsertRequest> insertValidator,
            IValidator<AppointmentUpdateRequest> updateValidator,
            IAuthenticatedUserAccessor currentUser)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
            _currentUser = currentUser;
        }

        private bool IsClient => _currentUser.IsInRole(RoleNames.Client);

        protected override async Task<IQueryable<Appointment>> IncludeRelatedEntitiesAsync(AppointmentSearch? search, IQueryable<Appointment> query)
        {
            if (IsClient)
            {
                var userId = _currentUser.GetUserId();
                query = query.Where(a => a.ClientId == userId);
            }
            else
            {
                var workshopId = await GetCurrentWorkshopIdAsync();
                query = query.Where(a => a.WorkshopId == workshopId);
            }

            return query
                .Include(a => a.Workshop)
                .Include(a => a.Client)
                .Include(a => a.Vehicle).ThenInclude(v => v!.VehicleBrand)
                .Include(a => a.ServiceCategory);
        }

        protected override IEnumerable<Appointment> ApplyFilters(IEnumerable<Appointment> query, AppointmentSearch? search)
        {
            if (search?.Status.HasValue == true)
            {
                query = query.Where(a => a.Status == search.Status.Value);
            }

            if (search?.DateFrom.HasValue == true)
            {
                query = query.Where(a => a.StartsAt >= search.DateFrom.Value.Date);
            }

            if (search?.DateTo.HasValue == true)
            {
                query = query.Where(a => a.StartsAt < search.DateTo.Value.Date.AddDays(1));
            }

            if (!string.IsNullOrWhiteSpace(search?.Text))
            {
                var text = search.Text.Trim();
                query = query.Where(a => Contains(a.Client?.FirstName + " " + a.Client?.LastName, text)
                                      || Contains(a.WalkInCustomerName, text)
                                      || Contains(a.WalkInVehicleDescription, text)
                                      || Contains(a.WalkInLicensePlate, text)
                                      || Contains(a.Vehicle?.VehicleBrand.Name + " " + a.Vehicle?.Model, text)
                                      || Contains(a.Vehicle?.LicensePlate, text));
            }

            return query.OrderBy(a => a.StartsAt);
        }

        protected override async Task BeforeInsertAsync(AppointmentInsertRequest request)
        {
            request.Note = TrimToNull(request.Note);
            request.WalkInCustomerName = TrimToNull(request.WalkInCustomerName);
            request.WalkInCustomerPhone = TrimToNull(request.WalkInCustomerPhone);
            request.WalkInVehicleDescription = TrimToNull(request.WalkInVehicleDescription);
            request.WalkInLicensePlate = string.IsNullOrWhiteSpace(request.WalkInLicensePlate)
                ? null
                : LicensePlates.Normalize(request.WalkInLicensePlate);

            if (IsClient)
            {
                // A client books only with their own vehicle; the walk-in fields are only for workshops.
                request.WalkInCustomerName = request.WalkInCustomerPhone = request.WalkInVehicleDescription = request.WalkInLicensePlate = null;
                if (request.WorkshopId is null or <= 0)
                {
                    throw Failure(nameof(request.WorkshopId), Messages.SelectWorkshop);
                }
                if (request.VehicleId is null or <= 0)
                {
                    throw Failure(nameof(request.VehicleId), Messages.SelectVehicle);
                }
            }
            else
            {
                request.WorkshopId = await GetCurrentWorkshopIdAsync();
                if (request.VehicleId is null or <= 0)
                {
                    request.VehicleId = null;
                    if (request.WalkInCustomerName == null || request.WalkInCustomerPhone == null
                        || request.WalkInVehicleDescription == null || request.WalkInLicensePlate == null)
                    {
                        throw Failure(nameof(request.VehicleId), Messages.SelectVehicleOrCustomer);
                    }
                }
                else
                {
                    request.WalkInCustomerName = request.WalkInCustomerPhone = request.WalkInVehicleDescription = request.WalkInLicensePlate = null;
                }
            }

            if (request.VehicleId != null)
            {
                var userId = _currentUser.GetUserId();
                var vehicleExists = await _dbContext.Vehicles
                    .AnyAsync(v => v.Id == request.VehicleId && (!IsClient || v.OwnerId == userId));
                if (!vehicleExists)
                {
                    throw Failure(nameof(request.VehicleId), Messages.SelectedVehicleNotFound);
                }
            }

            var workshop = await GetActiveWorkshopAsync(request.WorkshopId!.Value, nameof(request.WorkshopId));
            await EnsureServiceIsOfferedAsync(workshop.Id, request.ServiceCategoryId);
            await EnsureSlotIsFreeAsync(workshop, request.StartsAt, null);
        }

        protected override Appointment MapInsertRequestToEntity(AppointmentInsertRequest request)
        {
            var appointment = base.MapInsertRequestToEntity(request);
            appointment.WorkshopId = request.WorkshopId!.Value;
            appointment.ClientId = request.VehicleId == null
                ? null
                : _dbContext.Vehicles.Where(v => v.Id == request.VehicleId).Select(v => v.OwnerId).First();

            if (IsClient)
            {
                var vehicle = _dbContext.Vehicles
                    .Where(v => v.Id == request.VehicleId)
                    .Select(v => new { Client = v.Owner.FirstName + " " + v.Owner.LastName, Vehicle = v.VehicleBrand.Name + " " + v.Model })
                    .First();
                _dbContext.Activities.Add(new Activity
                {
                    WorkshopId = appointment.WorkshopId,
                    Type = ActivityType.AppointmentBooked,
                    ClientName = vehicle.Client,
                    VehicleName = vehicle.Vehicle,
                    AppointmentStartsAt = request.StartsAt
                });
            }

            // The workshop confirms appointments it enters itself; a client's booking waits for the workshop.
            appointment.Status = IsClient ? AppointmentStatus.Pending : AppointmentStatus.Approved;
            return appointment;
        }

        protected override async Task BeforeUpdateAsync(AppointmentUpdateRequest request, Appointment entity)
        {
            await EnsureCurrentWorkshopOwnsAsync(entity);
            if (!ActiveStatuses.Contains(entity.Status))
            {
                throw new ClientException(Messages.AppointmentCannotBeChanged);
            }

            request.Note = TrimToNull(request.Note);
            var workshop = await _dbContext.Workshops.FirstAsync(w => w.Id == entity.WorkshopId);
            await EnsureServiceIsOfferedAsync(workshop.Id, request.ServiceCategoryId);
            if (request.StartsAt != entity.StartsAt)
            {
                await EnsureSlotIsFreeAsync(workshop, request.StartsAt, entity.Id);
            }
        }

        protected override Task BeforeDeleteAsync(Appointment entity)
        {
            throw new ClientException(Messages.AppointmentCannotBeDeleted);
        }

        public async Task<AppointmentResponse> ChangeStatusAsync(int id, AppointmentStatus status)
        {
            var entity = await _dbContext.Appointments.FindAsync(id)
                ?? throw new KeyNotFoundException(Messages.RecordNotFound(id));

            if (IsClient)
            {
                // A client can only cancel their own appointment, and only before it starts.
                if (entity.ClientId != _currentUser.GetUserId() || status != AppointmentStatus.Cancelled)
                {
                    throw new KeyNotFoundException(Messages.RecordNotFound(id));
                }
                if (entity.StartsAt <= DateTime.Now)
                {
                    throw new ClientException(Messages.StartedAppointmentCannotBeCancelled);
                }
            }
            else
            {
                await EnsureCurrentWorkshopOwnsAsync(entity);
            }

            var allowed = status switch
            {
                AppointmentStatus.Approved => entity.Status == AppointmentStatus.Pending,
                AppointmentStatus.Cancelled => ActiveStatuses.Contains(entity.Status),
                _ => false
            };
            if (!allowed)
            {
                throw new ClientException(status switch
                {
                    AppointmentStatus.Approved => Messages.AppointmentCannotBeApproved,
                    _ => Messages.AppointmentCannotBeCancelled
                });
            }

            entity.Status = status;
            entity.UpdatedAt = DateTime.UtcNow;

            if (IsClient)
            {
                var clientName = await _dbContext.Users.Where(u => u.Id == entity.ClientId)
                    .Select(u => u.FirstName + " " + u.LastName).FirstAsync();
                _dbContext.Activities.Add(new Activity
                {
                    WorkshopId = entity.WorkshopId,
                    Type = ActivityType.AppointmentCancelled,
                    ClientName = clientName,
                    AppointmentStartsAt = entity.StartsAt
                });
            }

            await _dbContext.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task<List<AppointmentDayResponse>> GetAvailableDaysAsync(int workshopId, int year, int month)
        {
            if (year < 2000 || year > 2100 || month < 1 || month > 12)
            {
                throw new ClientException(Messages.InvalidMonth);
            }

            var workshop = await GetActiveWorkshopAsync(workshopId, nameof(workshopId));
            var first = new DateOnly(year, month, 1);
            var booked = await GetBookedStartsAsync(workshopId, first, first.AddMonths(1), null);

            var days = new List<AppointmentDayResponse>();
            for (var day = first; day.Month == month; day = day.AddDays(1))
            {
                days.Add(new AppointmentDayResponse
                {
                    Date = day,
                    IsAvailable = GetSlotStarts(workshop, day).Any(start => IsFree(start, booked))
                });
            }
            return days;
        }

        public async Task<List<AppointmentSlotResponse>> GetAvailableSlotsAsync(int workshopId, DateOnly date)
        {
            var workshop = await GetActiveWorkshopAsync(workshopId, nameof(workshopId));
            var booked = await GetBookedStartsAsync(workshopId, date, date.AddDays(1), null);

            return GetSlotStarts(workshop, date)
                .Select(start => new AppointmentSlotResponse { StartsAt = start, IsAvailable = IsFree(start, booked) })
                .ToList();
        }

        /// <summary>Starts of the one-hour slots of a day; none on Sundays.</summary>
        private static List<DateTime> GetSlotStarts(Workshop workshop, DateOnly date)
        {
            var starts = new List<DateTime>();
            if (date.DayOfWeek == DayOfWeek.Sunday)
            {
                return starts;
            }

            var dayStart = date.ToDateTime(TimeOnly.MinValue);
            for (var time = workshop.OpensAt.ToTimeSpan(); time + SlotLength <= workshop.ClosesAt.ToTimeSpan(); time += SlotLength)
            {
                starts.Add(dayStart + time);
            }
            return starts;
        }

        private static bool IsFree(DateTime start, HashSet<DateTime> booked)
        {
            return start > DateTime.Now && !booked.Contains(start);
        }

        private async Task<HashSet<DateTime>> GetBookedStartsAsync(int workshopId, DateOnly from, DateOnly to, int? exceptAppointmentId)
        {
            var fromTime = from.ToDateTime(TimeOnly.MinValue);
            var toTime = to.ToDateTime(TimeOnly.MinValue);
            var starts = await _dbContext.Appointments
                .Where(a => a.WorkshopId == workshopId
                         && a.StartsAt >= fromTime && a.StartsAt < toTime
                         && ActiveStatuses.Contains(a.Status)
                         && a.Id != exceptAppointmentId)
                .Select(a => a.StartsAt)
                .ToListAsync();
            return starts.ToHashSet();
        }

        private async Task EnsureSlotIsFreeAsync(Workshop workshop, DateTime startsAt, int? exceptAppointmentId)
        {
            var date = DateOnly.FromDateTime(startsAt);
            string? error = null;

            if (startsAt <= DateTime.Now)
            {
                error = Messages.AppointmentInPast;
            }
            else if (date.DayOfWeek == DayOfWeek.Sunday)
            {
                error = Messages.AppointmentNonWorkingDay;
            }
            else if (!GetSlotStarts(workshop, date).Contains(startsAt))
            {
                error = Messages.AppointmentOutsideSlots;
            }
            else if ((await GetBookedStartsAsync(workshop.Id, date, date.AddDays(1), exceptAppointmentId)).Contains(startsAt))
            {
                error = Messages.AppointmentSlotTaken;
            }

            if (error != null)
            {
                throw Failure(nameof(AppointmentInsertRequest.StartsAt), error);
            }
        }

        private async Task<Workshop> GetActiveWorkshopAsync(int workshopId, string field)
        {
            return await _dbContext.Workshops.FirstOrDefaultAsync(w => w.Id == workshopId && w.IsActive)
                ?? throw Failure(field, Messages.SelectedWorkshopNotFound);
        }

        private async Task EnsureServiceIsOfferedAsync(int workshopId, int serviceCategoryId)
        {
            if (!await _dbContext.WorkshopServiceCategories.AnyAsync(ws => ws.WorkshopId == workshopId && ws.ServiceCategoryId == serviceCategoryId))
            {
                throw Failure(nameof(AppointmentInsertRequest.ServiceCategoryId), Messages.ServiceNotOfferedByWorkshop);
            }
        }

        private Task<int?> GetCurrentWorkshopIdAsync()
        {
            return _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
        }

        /// <summary>An appointment of another workshop is reported as not found.</summary>
        private async Task EnsureCurrentWorkshopOwnsAsync(Appointment entity)
        {
            if (entity.WorkshopId != await GetCurrentWorkshopIdAsync())
            {
                throw new KeyNotFoundException(Messages.RecordNotFound(entity.Id));
            }
        }

        private static ValidationException Failure(string field, string message)
        {
            return new ValidationException(new[] { new ValidationFailure(field, message) });
        }

        private static string? TrimToNull(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static bool Contains(string? value, string text)
        {
            return value != null && value.Contains(text, StringComparison.OrdinalIgnoreCase);
        }
    }
}
