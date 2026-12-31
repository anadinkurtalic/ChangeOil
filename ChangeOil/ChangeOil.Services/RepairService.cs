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
    /// Repairs. A workshop employee opens a repair from an approved appointment of their workshop and leads it to the end;
    /// a client only reads the repairs of their own vehicles (live repair status in the mobile app).
    /// </summary>
    public class RepairService
        : BaseCRUDService<Repair, RepairResponse, RepairSearch, RepairInsertRequest, RepairUpdateRequest>,
          IRepairService
    {
        private readonly IAuthenticatedUserAccessor _currentUser;
        private readonly IValidator<RepairFinishRequest> _finishValidator;
        private readonly IValidator<RepairPartInsertRequest> _partValidator;
        private readonly IValidator<ReplacementVehicleReservationRequest> _reservationValidator;

        /// <summary>A client can reserve a replacement vehicle only for repairs estimated to take longer than this.</summary>
        private const int MinDaysForReplacementVehicle = 3;

        /// <summary>A reservation (30 days at most) can be extended for a repair that takes longer, up to this many days in total.</summary>
        private const int MaxReservationDaysWithExtension = 60;

        // The appointment checked in BeforeInsertAsync; it is marked as completed together with the new repair.
        private Appointment? _appointment;

        public RepairService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<RepairInsertRequest> insertValidator,
            IValidator<RepairUpdateRequest> updateValidator,
            IValidator<RepairFinishRequest> finishValidator,
            IValidator<RepairPartInsertRequest> partValidator,
            IValidator<ReplacementVehicleReservationRequest> reservationValidator,
            IAuthenticatedUserAccessor currentUser)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
            _finishValidator = finishValidator;
            _partValidator = partValidator;
            _reservationValidator = reservationValidator;
            _currentUser = currentUser;
        }

        private bool IsClient => _currentUser.IsInRole(RoleNames.Client);

        protected override async Task<IQueryable<Repair>> IncludeRelatedEntitiesAsync(RepairSearch? search, IQueryable<Repair> query)
        {
            if (IsClient)
            {
                var userId = _currentUser.GetUserId();
                query = query.Where(r => r.Appointment.ClientId == userId);
            }
            else
            {
                var workshopId = await GetCurrentWorkshopIdAsync();
                query = query.Where(r => r.Appointment.WorkshopId == workshopId);
            }

            return query
                .Include(r => r.Appointment).ThenInclude(a => a.Workshop)
                .Include(r => r.Appointment).ThenInclude(a => a.Client)
                .Include(r => r.Appointment).ThenInclude(a => a.Vehicle).ThenInclude(v => v!.VehicleBrand)
                .Include(r => r.Appointment).ThenInclude(a => a.ServiceCategory)
                .Include(r => r.Parts).ThenInclude(rp => rp.Part)
                .Include(r => r.ReplacementVehicleReservation).ThenInclude(res => res!.ReplacementVehicle).ThenInclude(v => v.VehicleBrand)
                .Include(r => r.Payment);
        }

        protected override IEnumerable<Repair> ApplyFilters(IEnumerable<Repair> query, RepairSearch? search)
        {
            if (search?.Status.HasValue == true)
            {
                query = query.Where(r => r.Status == search.Status.Value);
            }

            if (search?.DateFrom.HasValue == true)
            {
                query = query.Where(r => r.StartedAt >= search.DateFrom.Value.Date);
            }

            if (search?.DateTo.HasValue == true)
            {
                query = query.Where(r => r.StartedAt < search.DateTo.Value.Date.AddDays(1));
            }

            if (!string.IsNullOrWhiteSpace(search?.Text))
            {
                var text = search.Text.Trim().TrimStart('#');
                query = query.Where(r => r.Id.ToString() == text
                                      || Contains(r.ProblemDescription, text)
                                      || Contains(r.Appointment.Client?.FirstName + " " + r.Appointment.Client?.LastName, text)
                                      || Contains(r.Appointment.WalkInCustomerName, text)
                                      || Contains(r.Appointment.WalkInVehicleDescription, text)
                                      || Contains(r.Appointment.WalkInLicensePlate, text)
                                      || Contains(r.Appointment.Vehicle?.VehicleBrand.Name + " " + r.Appointment.Vehicle?.Model, text)
                                      || Contains(r.Appointment.Vehicle?.LicensePlate, text));
            }

            // Newest first: the repairs that came in last are on top of every tab.
            return query.OrderByDescending(r => r.StartedAt);
        }

        protected override async Task BeforeInsertAsync(RepairInsertRequest request)
        {
            request.ProblemDescription = request.ProblemDescription.Trim();

            var workshopId = await GetCurrentWorkshopIdAsync();
            _appointment = await _dbContext.Appointments
                .FirstOrDefaultAsync(a => a.Id == request.AppointmentId && a.WorkshopId == workshopId)
                ?? throw Failure(nameof(request.AppointmentId), Messages.SelectedAppointmentNotFound);

            if (await _dbContext.Repairs.AnyAsync(r => r.AppointmentId == request.AppointmentId))
            {
                throw Failure(nameof(request.AppointmentId), Messages.AppointmentAlreadyHasRepair);
            }

            if (_appointment.Status != AppointmentStatus.Approved)
            {
                throw Failure(nameof(request.AppointmentId), Messages.RepairNeedsApprovedAppointment);
            }
        }

        protected override Repair MapInsertRequestToEntity(RepairInsertRequest request)
        {
            var repair = base.MapInsertRequestToEntity(request);
            repair.Status = RepairStatus.InProgress;
            repair.StartedAt = DateTime.Now;

            // The client came, so the appointment is completed in the same SaveChanges call as the new repair.
            _appointment!.Status = AppointmentStatus.Completed;
            _appointment.UpdatedAt = DateTime.UtcNow;
            return repair;
        }

        protected override async Task BeforeUpdateAsync(RepairUpdateRequest request, Repair entity)
        {
            await EnsureCurrentWorkshopOwnsAsync(entity);
            if (entity.Status == RepairStatus.Finished)
            {
                throw new ClientException(Messages.RepairCannotBeChanged);
            }

            request.ProblemDescription = request.ProblemDescription.Trim();
        }

        protected override Task BeforeDeleteAsync(Repair entity)
        {
            throw new ClientException(Messages.RepairCannotBeDeleted);
        }

        public Task<RepairResponse> WaitForPartsAsync(int id)
        {
            return ChangeStatusAsync(id, RepairStatus.InProgress, RepairStatus.WaitingForParts, Messages.RepairCannotWaitForParts, null);
        }

        public Task<RepairResponse> ResumeAsync(int id)
        {
            return ChangeStatusAsync(id, RepairStatus.WaitingForParts, RepairStatus.InProgress, Messages.RepairCannotResume, null);
        }

        public async Task<RepairResponse> FinishAsync(int id, RepairFinishRequest request)
        {
            await _finishValidator.ValidateAndThrowAsync(request);
            return await ChangeStatusAsync(id, RepairStatus.InProgress, RepairStatus.Finished, Messages.RepairCannotBeFinished, request.LabourPrice);
        }

        public async Task<RepairResponse> AddPartAsync(int id, RepairPartInsertRequest request)
        {
            await _partValidator.ValidateAndThrowAsync(request);
            var repair = await GetOpenRepairAsync(id);

            var workshopId = await GetCurrentWorkshopIdAsync();
            var part = await _dbContext.Parts.FirstOrDefaultAsync(p => p.Id == request.PartId && p.WorkshopId == workshopId)
                ?? throw Failure(nameof(request.PartId), Messages.SelectedPartNotFound);

            var line = repair.Parts.FirstOrDefault(rp => rp.PartId == part.Id);
            if (line == null)
            {
                repair.Parts.Add(new RepairPart { PartId = part.Id, Quantity = request.Quantity, UnitPrice = part.Price });
            }
            else if (line.Quantity + request.Quantity > 1000)
            {
                throw Failure(nameof(request.Quantity), Messages.QuantityRange);
            }
            else
            {
                line.Quantity += request.Quantity;
            }

            repair.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task<RepairResponse> RemovePartAsync(int id, int repairPartId)
        {
            var repair = await GetOpenRepairAsync(id);
            var line = repair.Parts.FirstOrDefault(rp => rp.Id == repairPartId)
                ?? throw new KeyNotFoundException(Messages.RecordNotFound(repairPartId));

            repair.Parts.Remove(line);
            repair.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task<RepairResponse> ReserveReplacementVehicleAsync(int id, ReplacementVehicleReservationRequest request)
        {
            await _reservationValidator.ValidateAndThrowAsync(request);
            var repair = await GetAccessibleRepairAsync(id);

            if (repair.Status == RepairStatus.Finished)
            {
                throw new ClientException(Messages.RepairCannotBeChanged);
            }
            if (IsClient && repair.EstimatedDaysMax <= MinDaysForReplacementVehicle)
            {
                throw new ClientException(Messages.ReplacementVehicleOnlyForLongRepairs);
            }
            if (await _dbContext.ReplacementVehicleReservations.AnyAsync(r => r.RepairId == id))
            {
                throw new ClientException(Messages.RepairAlreadyHasReplacementVehicle);
            }

            var vehicleExists = await _dbContext.ReplacementVehicles
                .AnyAsync(v => v.Id == request.ReplacementVehicleId && v.WorkshopId == repair.Appointment.WorkshopId);
            if (!vehicleExists)
            {
                throw Failure(nameof(request.ReplacementVehicleId), Messages.SelectedReplacementVehicleNotFound);
            }

            var overlaps = await _dbContext.ReplacementVehicleReservations
                .AnyAsync(r => r.ReplacementVehicleId == request.ReplacementVehicleId
                            && r.DateFrom <= request.DateTo
                            && ((r.ReturnedOn == null && r.DateTo >= request.DateFrom) || (r.ReturnedOn != null && r.ReturnedOn > request.DateFrom)));
            if (overlaps)
            {
                throw Failure(nameof(request.DateFrom), Messages.ReplacementVehicleNotAvailable);
            }

            _dbContext.ReplacementVehicleReservations.Add(new ReplacementVehicleReservation
            {
                ReplacementVehicleId = request.ReplacementVehicleId,
                RepairId = id,
                DateFrom = request.DateFrom,
                DateTo = request.DateTo
            });
            await _dbContext.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task<RepairResponse> CancelReplacementVehicleAsync(int id)
        {
            await GetAccessibleRepairAsync(id);
            var reservation = await _dbContext.ReplacementVehicleReservations.FirstOrDefaultAsync(r => r.RepairId == id)
                ?? throw new ClientException(Messages.RepairHasNoReplacementVehicle);

            // Once the client has the vehicle, the reservation is history: the workshop marks it as returned instead.
            if (reservation.DateFrom <= ReplacementAvailability.Today)
            {
                throw new ClientException(IsClient ? Messages.StartedReservationCannotBeCancelled : Messages.ReservationStartedUseReturn);
            }

            _dbContext.ReplacementVehicleReservations.Remove(reservation);
            await _dbContext.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task<List<ReservationConflictResponse>> GetExtensionConflictsAsync(int id, DateOnly dateTo)
        {
            var reservation = await GetExtendableReservationAsync(id, dateTo);
            var conflicts = await FindConflictsAsync(reservation, dateTo);
            return conflicts.Select(ToConflictResponse).ToList();
        }

        public async Task<ReplacementVehicleExtensionResponse> ExtendReplacementVehicleAsync(int id, ReplacementVehicleExtensionRequest request)
        {
            var reservation = await GetExtendableReservationAsync(id, request.DateTo);
            var conflicts = await FindConflictsAsync(reservation, request.DateTo);

            // Another client who already drives the vehicle cannot lose it.
            if (conflicts.Any(c => c.DateFrom <= ReplacementAvailability.Today))
            {
                throw Failure(nameof(request.DateTo), Messages.ReplacementVehicleWithAnotherClient);
            }

            var vehicleName = $"{reservation.ReplacementVehicle.VehicleBrand.Name} {reservation.ReplacementVehicle.Model}";
            foreach (var conflict in conflicts)
            {
                _dbContext.ReplacementVehicleReservations.Remove(conflict);
                _dbContext.Activities.Add(new Activity
                {
                    WorkshopId = conflict.Repair.Appointment.WorkshopId,
                    Type = ActivityType.ReplacementReservationCancelled,
                    RepairId = conflict.RepairId,
                    ClientName = ClientNameOf(conflict.Repair.Appointment),
                    VehicleName = vehicleName
                });
            }

            reservation.DateTo = request.DateTo;
            await _dbContext.SaveChangesAsync();

            return new ReplacementVehicleExtensionResponse
            {
                Repair = await GetByIdAsync(id),
                CancelledReservations = conflicts.Select(ToConflictResponse).ToList()
            };
        }

        public async Task<RepairResponse> ReturnReplacementVehicleAsync(int id)
        {
            var repair = await GetAccessibleRepairAsync(id);
            var reservation = await _dbContext.ReplacementVehicleReservations.FirstOrDefaultAsync(r => r.RepairId == repair.Id)
                ?? throw new ClientException(Messages.RepairHasNoReplacementVehicle);

            if (reservation.ReturnedOn != null)
            {
                throw new ClientException(Messages.ReservationAlreadyReturned);
            }
            if (reservation.DateFrom > ReplacementAvailability.Today)
            {
                throw new ClientException(Messages.ReservationNotStarted);
            }

            reservation.ReturnedOn = ReplacementAvailability.Today;
            await _dbContext.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        /// <summary>The reservation of an open repair of the workshop that can be extended until <paramref name="dateTo"/>.</summary>
        private async Task<ReplacementVehicleReservation> GetExtendableReservationAsync(int id, DateOnly dateTo)
        {
            var repair = await GetOpenRepairAsync(id);
            var reservation = await _dbContext.ReplacementVehicleReservations
                .Include(r => r.ReplacementVehicle).ThenInclude(v => v.VehicleBrand)
                .FirstOrDefaultAsync(r => r.RepairId == repair.Id)
                ?? throw new ClientException(Messages.RepairHasNoReplacementVehicle);

            if (reservation.ReturnedOn != null)
            {
                throw new ClientException(Messages.ReservationAlreadyReturned);
            }
            if (dateTo <= reservation.DateTo)
            {
                throw Failure(nameof(ReplacementVehicleExtensionRequest.DateTo), Messages.ExtensionMustBeLater(reservation.DateTo.ToString("dd.MM.yyyy.")));
            }
            if (dateTo.DayNumber - reservation.DateFrom.DayNumber + 1 > MaxReservationDaysWithExtension)
            {
                throw Failure(nameof(ReplacementVehicleExtensionRequest.DateTo), Messages.ReservationExtensionTooLong);
            }
            return reservation;
        }

        /// <summary>Reservations of the same vehicle that take any day of the extension (after the current return day).</summary>
        private async Task<List<ReplacementVehicleReservation>> FindConflictsAsync(ReplacementVehicleReservation reservation, DateOnly dateTo)
        {
            var currentEnd = reservation.DateTo;
            return await _dbContext.ReplacementVehicleReservations
                .Include(r => r.Repair).ThenInclude(rp => rp.Appointment).ThenInclude(a => a.Client)
                .Where(r => r.Id != reservation.Id
                         && r.ReplacementVehicleId == reservation.ReplacementVehicleId
                         && r.DateFrom <= dateTo
                         && ((r.ReturnedOn == null && r.DateTo > currentEnd) || (r.ReturnedOn != null && r.ReturnedOn > currentEnd.AddDays(1))))
                .OrderBy(r => r.DateFrom)
                .ToListAsync();
        }

        private static ReservationConflictResponse ToConflictResponse(ReplacementVehicleReservation reservation)
        {
            return new ReservationConflictResponse
            {
                RepairId = reservation.RepairId,
                ClientName = ClientNameOf(reservation.Repair.Appointment),
                DateFrom = reservation.DateFrom,
                DateTo = reservation.DateTo
            };
        }

        private static string ClientNameOf(Appointment appointment)
        {
            return appointment.Client != null
                ? $"{appointment.Client.FirstName} {appointment.Client.LastName}"
                : appointment.WalkInCustomerName ?? string.Empty;
        }

        /// <summary>A repair the signed-in user may see: their own (client) or of their workshop (employee).</summary>
        private async Task<Repair> GetAccessibleRepairAsync(int id)
        {
            var repair = await _dbContext.Repairs.Include(r => r.Appointment).FirstOrDefaultAsync(r => r.Id == id)
                ?? throw new KeyNotFoundException(Messages.RecordNotFound(id));

            if (IsClient)
            {
                if (repair.Appointment.ClientId != _currentUser.GetUserId())
                {
                    throw new KeyNotFoundException(Messages.RecordNotFound(id));
                }
            }
            else
            {
                await EnsureCurrentWorkshopOwnsAsync(repair);
            }
            return repair;
        }

        /// <summary>A repair of the current workshop that is not finished, with its parts loaded.</summary>
        private async Task<Repair> GetOpenRepairAsync(int id)
        {
            var repair = await _dbContext.Repairs
                .Include(r => r.Appointment)
                .Include(r => r.Parts)
                .FirstOrDefaultAsync(r => r.Id == id)
                ?? throw new KeyNotFoundException(Messages.RecordNotFound(id));
            await EnsureCurrentWorkshopOwnsAsync(repair);

            if (repair.Status == RepairStatus.Finished)
            {
                throw new ClientException(Messages.RepairCannotBeChanged);
            }
            return repair;
        }

        private async Task<RepairResponse> ChangeStatusAsync(int id, RepairStatus from, RepairStatus to, string notAllowedMessage, decimal? labourPrice)
        {
            var entity = await _dbContext.Repairs.Include(r => r.Appointment).FirstOrDefaultAsync(r => r.Id == id)
                ?? throw new KeyNotFoundException(Messages.RecordNotFound(id));
            await EnsureCurrentWorkshopOwnsAsync(entity);

            if (entity.Status != from)
            {
                throw new ClientException(notAllowedMessage);
            }

            entity.Status = to;
            if (to == RepairStatus.Finished)
            {
                entity.LabourPrice = labourPrice;
                entity.FinishedAt = DateTime.Now;

                var appointment = entity.Appointment;
                var vehicleName = appointment.VehicleId == null
                    ? appointment.WalkInVehicleDescription
                    : await _dbContext.Vehicles.Where(v => v.Id == appointment.VehicleId)
                        .Select(v => v.VehicleBrand.Name + " " + v.Model).FirstAsync();
                _dbContext.Activities.Add(new Activity
                {
                    WorkshopId = appointment.WorkshopId,
                    Type = ActivityType.RepairFinished,
                    RepairId = entity.Id,
                    VehicleName = vehicleName
                });
            }
            entity.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        private Task<int?> GetCurrentWorkshopIdAsync()
        {
            return _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
        }

        /// <summary>A repair of another workshop is reported as not found.</summary>
        private async Task EnsureCurrentWorkshopOwnsAsync(Repair entity)
        {
            var appointmentWorkshopId = entity.Appointment?.WorkshopId
                ?? await _dbContext.Appointments.Where(a => a.Id == entity.AppointmentId).Select(a => a.WorkshopId).FirstAsync();
            if (appointmentWorkshopId != await GetCurrentWorkshopIdAsync())
            {
                throw new KeyNotFoundException(Messages.RecordNotFound(entity.Id));
            }
        }

        private static ValidationException Failure(string field, string message)
        {
            return new ValidationException(new[] { new ValidationFailure(field, message) });
        }

        private static bool Contains(string? value, string text)
        {
            return value != null && value.Contains(text, StringComparison.OrdinalIgnoreCase);
        }
    }
}
