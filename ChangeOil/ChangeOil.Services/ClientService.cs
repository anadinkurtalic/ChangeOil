using ChangeOil.Model.Enums;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
using ChangeOil.Services.Localization;
using ChangeOil.Services.Resources;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    /// <summary>
    /// Clients of the signed-in employee's workshop: registered users with at least one appointment there.
    /// The numbers (vehicles, repairs, visits, money) are calculated in the database, so this service does not use the
    /// in-memory filtering of BaseReadService. Only the history in this workshop is shown, not the client's visits elsewhere.
    /// </summary>
    public class ClientService : IClientService
    {
        private readonly ChangeOilDbContext _dbContext;
        private readonly IAuthenticatedUserAccessor _currentUser;

        public ClientService(ChangeOilDbContext dbContext, IAuthenticatedUserAccessor currentUser)
        {
            _dbContext = dbContext;
            _currentUser = currentUser;
        }

        public async Task<PageResult<ClientResponse>> GetAllAsync(ClientSearch? search = null)
        {
            var workshopId = await _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
            var query = ClientsOf(workshopId);

            if (!string.IsNullOrWhiteSpace(search?.Text))
            {
                var text = search.Text.Trim();
                query = query.Where(u => (u.FirstName + " " + u.LastName).Contains(text)
                                      || u.Email.Contains(text)
                                      || (u.PhoneNumber != null && u.PhoneNumber.Contains(text))
                                      || _dbContext.Vehicles.Any(v => v.OwnerId == u.Id && v.LicensePlate.Contains(text)));
            }

            int? totalCount = search?.IncludeTotalCount == true ? await query.CountAsync() : null;

            query = query.OrderBy(u => u.LastName).ThenBy(u => u.FirstName);
            if (search?.Page.HasValue == true && search.PageSize.HasValue)
            {
                query = query.Skip((search.Page.Value - 1) * search.PageSize.Value);
            }
            if (search?.PageSize.HasValue == true)
            {
                query = query.Take(search.PageSize.Value);
            }

            return new PageResult<ClientResponse>
            {
                Items = await Project(query, workshopId).ToListAsync(),
                TotalCount = totalCount
            };
        }

        public async Task<ClientResponse> GetByIdAsync(int id)
        {
            var workshopId = await _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
            return await Project(ClientsOf(workshopId).Where(u => u.Id == id), workshopId).FirstOrDefaultAsync()
                ?? throw new KeyNotFoundException(Messages.RecordNotFound(id));
        }

        public async Task<ClientHistoryResponse> GetHistoryAsync(int clientId)
        {
            var client = await GetByIdAsync(clientId);
            var workshopId = await _dbContext.GetCurrentWorkshopIdAsync(_currentUser);

            var vehicles = await _dbContext.Vehicles
                .Include(v => v.VehicleBrand)
                .Include(v => v.FuelType)
                .Where(v => v.OwnerId == clientId)
                .OrderBy(v => v.VehicleBrand.Name).ThenBy(v => v.Model)
                .ToListAsync();

            var repairs = await _dbContext.Repairs
                .Include(r => r.Appointment).ThenInclude(a => a.ServiceCategory)
                .Include(r => r.Parts).ThenInclude(p => p.Part)
                .Where(r => r.Appointment.WorkshopId == workshopId && r.Appointment.ClientId == clientId)
                .OrderByDescending(r => r.StartedAt)
                .ToListAsync();

            return new ClientHistoryResponse
            {
                Client = client,
                Vehicles = vehicles.Select(v => new ClientVehicleHistoryResponse
                {
                    VehicleId = v.Id,
                    VehicleName = $"{v.VehicleBrand.Name} {v.Model}",
                    LicensePlate = v.LicensePlate,
                    Year = v.Year,
                    FuelTypeName = LocalizedText.Pick(v.FuelType.NameEn, v.FuelType.NameBs),
                    Repairs = repairs.Where(r => r.Appointment.VehicleId == v.Id).Select(r => new ClientRepairHistoryResponse
                    {
                        RepairId = r.Id,
                        StartedAt = r.StartedAt,
                        FinishedAt = r.FinishedAt,
                        ServiceName = LocalizedText.Pick(r.Appointment.ServiceCategory.NameEn, r.Appointment.ServiceCategory.NameBs),
                        ProblemDescription = r.ProblemDescription,
                        Status = r.Status,
                        TotalPrice = (r.LabourPrice ?? 0) + r.Parts.Sum(p => p.Quantity * p.UnitPrice),
                        Parts = r.Parts.OrderBy(p => p.Part.Name).Select(p => $"{p.Part.Name} × {p.Quantity}").ToList()
                    }).ToList()
                }).ToList()
            };
        }

        /// <summary>Users who booked at least one appointment in the workshop (clients without an account are not users).</summary>
        private IQueryable<User> ClientsOf(int? workshopId)
        {
            return _dbContext.Users.Where(u => _dbContext.Appointments.Any(a => a.WorkshopId == workshopId && a.ClientId == u.Id));
        }

        private IQueryable<ClientResponse> Project(IQueryable<User> query, int? workshopId)
        {
            return query.Select(u => new ClientResponse
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                VehicleCount = _dbContext.Vehicles.Count(v => v.OwnerId == u.Id),
                RepairCount = _dbContext.Repairs.Count(r => r.Appointment.WorkshopId == workshopId && r.Appointment.ClientId == u.Id),
                FirstVisitAt = _dbContext.Appointments
                    .Where(a => a.WorkshopId == workshopId && a.ClientId == u.Id && a.Status != AppointmentStatus.Cancelled)
                    .Min(a => (DateTime?)a.StartsAt),
                LastVisitAt = _dbContext.Appointments
                    .Where(a => a.WorkshopId == workshopId && a.ClientId == u.Id && a.Status == AppointmentStatus.Completed)
                    .Max(a => (DateTime?)a.StartsAt),
                TotalPaid = _dbContext.Payments
                    .Where(p => p.Repair.Appointment.WorkshopId == workshopId && p.Repair.Appointment.ClientId == u.Id)
                    .Sum(p => (decimal?)p.Amount) ?? 0
            });
        }
    }
}
