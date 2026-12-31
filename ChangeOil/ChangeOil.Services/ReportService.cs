using ChangeOil.Model.Enums;
using ChangeOil.Model.Exceptions;
using ChangeOil.Model.Responses;
using ChangeOil.Services.Database;
using ChangeOil.Services.Localization;
using ChangeOil.Services.Reports;
using ChangeOil.Services.Resources;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    /// <summary>
    /// Business reports, made from the entered repairs and payments: how much was earned, how much work was done and which
    /// parts were used the most. Money received counts by the day of the payment, work by the day the repair was finished.
    /// </summary>
    public class ReportService : IReportService
    {
        private const int MaxPeriodDays = 366;
        private const int TopPartsCount = 10;

        private readonly ChangeOilDbContext _dbContext;
        private readonly IAuthenticatedUserAccessor _currentUser;

        public ReportService(ChangeOilDbContext dbContext, IAuthenticatedUserAccessor currentUser)
        {
            _dbContext = dbContext;
            _currentUser = currentUser;
        }

        public async Task<ReportResponse> GetAsync(DateOnly dateFrom, DateOnly dateTo)
        {
            if (dateFrom > dateTo || dateTo.DayNumber - dateFrom.DayNumber + 1 > MaxPeriodDays)
            {
                throw new ClientException(Messages.InvalidReportPeriod);
            }

            var workshopId = await _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
            var workshopName = await _dbContext.Workshops.Where(w => w.Id == workshopId).Select(w => w.Name).FirstOrDefaultAsync() ?? string.Empty;
            var from = dateFrom.ToDateTime(TimeOnly.MinValue);
            var to = dateTo.AddDays(1).ToDateTime(TimeOnly.MinValue);

            var payments = await _dbContext.Payments
                .Where(p => p.Repair.Appointment.WorkshopId == workshopId && p.PaidAt >= from && p.PaidAt < to)
                .Select(p => new { p.Amount, p.Method })
                .ToListAsync();

            var repairs = await _dbContext.Repairs
                .Include(r => r.Appointment).ThenInclude(a => a.ServiceCategory)
                .Include(r => r.Parts).ThenInclude(p => p.Part)
                .Include(r => r.Payment)
                .Where(r => r.Appointment.WorkshopId == workshopId
                         && r.Status == RepairStatus.Finished
                         && r.FinishedAt >= from && r.FinishedAt < to)
                .ToListAsync();

            decimal PriceOf(Repair r) => (r.LabourPrice ?? 0) + r.Parts.Sum(p => p.Quantity * p.UnitPrice);
            var repairsTotal = repairs.Sum(PriceOf);
            var unpaid = repairs.Where(r => r.Payment == null).ToList();

            return new ReportResponse
            {
                WorkshopName = workshopName,
                DateFrom = dateFrom,
                DateTo = dateTo,
                Earnings = payments.Sum(p => p.Amount),
                EarningsCash = payments.Where(p => p.Method == PaymentMethod.Cash).Sum(p => p.Amount),
                EarningsPayPal = payments.Where(p => p.Method == PaymentMethod.PayPal).Sum(p => p.Amount),
                FinishedRepairs = repairs.Count,
                LabourTotal = repairs.Sum(r => r.LabourPrice ?? 0),
                PartsTotal = repairs.Sum(r => r.Parts.Sum(p => p.Quantity * p.UnitPrice)),
                RepairsTotal = repairsTotal,
                AverageRepairPrice = repairs.Count == 0 ? 0 : Math.Round(repairsTotal / repairs.Count, 2),
                AverageDurationDays = repairs.Count == 0
                    ? 0
                    : Math.Round(repairs.Average(r => (r.FinishedAt!.Value - r.StartedAt).TotalDays), 1),
                UnpaidRepairs = unpaid.Count,
                UnpaidAmount = unpaid.Sum(PriceOf),
                Services = repairs
                    .GroupBy(r => LocalizedText.Pick(r.Appointment.ServiceCategory.NameEn, r.Appointment.ServiceCategory.NameBs))
                    .Select(g => new ReportServiceResponse { ServiceName = g.Key, Repairs = g.Count(), Amount = g.Sum(PriceOf) })
                    .OrderByDescending(s => s.Amount)
                    .ToList(),
                Parts = repairs
                    .SelectMany(r => r.Parts)
                    .GroupBy(p => p.Part.Name)
                    .Select(g => new ReportPartResponse
                    {
                        PartName = g.Key,
                        Quantity = g.Sum(p => p.Quantity),
                        Amount = g.Sum(p => p.Quantity * p.UnitPrice)
                    })
                    .OrderByDescending(p => p.Quantity).ThenByDescending(p => p.Amount)
                    .Take(TopPartsCount)
                    .ToList()
            };
        }

        public async Task<byte[]> GeneratePdfAsync(DateOnly dateFrom, DateOnly dateTo)
        {
            return ReportDocument.Generate(await GetAsync(dateFrom, dateTo));
        }
    }
}
