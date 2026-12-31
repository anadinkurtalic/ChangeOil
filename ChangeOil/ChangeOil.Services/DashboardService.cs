using ChangeOil.Model.Enums;
using ChangeOil.Model.Responses;
using ChangeOil.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    /// <summary>Cards and the weekly chart of the dashboard; the list of recent activities comes from the activities.</summary>
    public class DashboardService : IDashboardService
    {
        private readonly ChangeOilDbContext _dbContext;
        private readonly IAuthenticatedUserAccessor _currentUser;

        public DashboardService(ChangeOilDbContext dbContext, IAuthenticatedUserAccessor currentUser)
        {
            _dbContext = dbContext;
            _currentUser = currentUser;
        }

        public async Task<DashboardResponse> GetAsync()
        {
            var workshopId = await _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
            var now = DateTime.Now;

            // This month until now, and the same days of the previous month.
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var lastMonthStart = monthStart.AddMonths(-1);
            var lastMonthEnd = Earlier(lastMonthStart.AddDays(now.Day).Add(now.TimeOfDay), monthStart);

            var payments = _dbContext.Payments.Where(p => p.Repair.Appointment.WorkshopId == workshopId);
            var earnings = await payments.Where(p => p.PaidAt >= monthStart && p.PaidAt <= now).SumAsync(p => (decimal?)p.Amount) ?? 0;
            var earningsBefore = await payments.Where(p => p.PaidAt >= lastMonthStart && p.PaidAt < lastMonthEnd).SumAsync(p => (decimal?)p.Amount) ?? 0;

            var appointments = _dbContext.Appointments.Where(a => a.WorkshopId == workshopId && a.Status != AppointmentStatus.Cancelled);
            var appointmentCount = await appointments.CountAsync(a => a.StartsAt >= monthStart && a.StartsAt <= now);
            var appointmentCountBefore = await appointments.CountAsync(a => a.StartsAt >= lastMonthStart && a.StartsAt < lastMonthEnd);

            var firstVisits = await appointments
                .Where(a => a.ClientId != null)
                .GroupBy(a => a.ClientId)
                .Select(g => g.Min(a => a.StartsAt))
                .ToListAsync();
            var newClients = firstVisits.Count(d => d >= monthStart && d <= now);
            var newClientsBefore = firstVisits.Count(d => d >= lastMonthStart && d < lastMonthEnd);

            var vehiclesInWorkshop = await _dbContext.Repairs
                .CountAsync(r => r.Appointment.WorkshopId == workshopId && r.Status != RepairStatus.Finished);

            // Monday of this week; booked appointments of the coming days count too, because they show the expected load.
            var weekStart = now.Date.AddDays(-(((int)now.DayOfWeek + 6) % 7));
            var lastWeekStart = weekStart.AddDays(-7);
            var weekStarts = await appointments
                .Where(a => a.StartsAt >= lastWeekStart && a.StartsAt < weekStart.AddDays(7))
                .Select(a => a.StartsAt)
                .ToListAsync();

            return new DashboardResponse
            {
                Earnings = earnings,
                EarningsChangePercent = ChangePercent((double)earnings, (double)earningsBefore),
                Appointments = appointmentCount,
                AppointmentsChangePercent = ChangePercent(appointmentCount, appointmentCountBefore),
                VehiclesInWorkshop = vehiclesInWorkshop,
                NewClients = newClients,
                NewClientsChangePercent = ChangePercent(newClients, newClientsBefore),
                Days = Enumerable.Range(0, 6).Select(day => new DashboardDayResponse
                {
                    DayOfWeek = day + 1,
                    ThisWeek = weekStarts.Count(s => s.Date == weekStart.AddDays(day)),
                    LastWeek = weekStarts.Count(s => s.Date == lastWeekStart.AddDays(day))
                }).ToList()
            };
        }

        private static double? ChangePercent(double current, double before)
        {
            return before == 0 ? null : Math.Round((current - before) / before * 100, 1);
        }

        private static DateTime Earlier(DateTime a, DateTime b) => a < b ? a : b;
    }
}
