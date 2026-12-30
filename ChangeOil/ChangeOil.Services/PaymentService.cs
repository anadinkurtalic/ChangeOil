using ChangeOil.Model.Access;
using ChangeOil.Model.Enums;
using ChangeOil.Model.Exceptions;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services.Database;
using ChangeOil.Services.Payments;
using ChangeOil.Services.Resources;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    /// <summary>
    /// Payments of finished repairs. The amount is always the price of the repair (labour + parts) calculated here, never
    /// a value sent by the app. Clients pay their own repairs with PayPal; employees record cash payments at the workshop.
    /// </summary>
    public class PaymentService : BaseReadService<Payment, PaymentResponse, PaymentSearch>, IPaymentService
    {
        /// <summary>PayPal does not support KM; the KM is pegged to the euro at this fixed rate.</summary>
        private const decimal KmPerEuro = 1.95583m;

        private const string PayPalCurrency = "EUR";

        private readonly IAuthenticatedUserAccessor _currentUser;
        private readonly IPayPalClient _payPalClient;
        private readonly PayPalSettings _payPalSettings;

        public PaymentService(
            ChangeOilDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IAuthenticatedUserAccessor currentUser,
            IPayPalClient payPalClient,
            PayPalSettings payPalSettings)
            : base(mapper, dbContext)
        {
            _currentUser = currentUser;
            _payPalClient = payPalClient;
            _payPalSettings = payPalSettings;
        }

        private bool IsClient => _currentUser.IsInRole(RoleNames.Client);

        protected override async Task<IQueryable<Payment>> IncludeRelatedEntitiesAsync(PaymentSearch? search, IQueryable<Payment> query)
        {
            if (IsClient)
            {
                var userId = _currentUser.GetUserId();
                query = query.Where(p => p.Repair.Appointment.ClientId == userId);
            }
            else
            {
                var workshopId = await _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
                query = query.Where(p => p.Repair.Appointment.WorkshopId == workshopId);
            }

            return query
                .Include(p => p.Repair).ThenInclude(r => r.Appointment).ThenInclude(a => a.Client)
                .Include(p => p.Repair).ThenInclude(r => r.Appointment).ThenInclude(a => a.Vehicle).ThenInclude(v => v!.VehicleBrand);
        }

        protected override IEnumerable<Payment> ApplyFilters(IEnumerable<Payment> query, PaymentSearch? search)
        {
            if (search?.Method.HasValue == true)
            {
                query = query.Where(p => p.Method == search.Method.Value);
            }

            if (search?.DateFrom.HasValue == true)
            {
                query = query.Where(p => p.PaidAt >= search.DateFrom.Value.Date);
            }

            if (search?.DateTo.HasValue == true)
            {
                query = query.Where(p => p.PaidAt < search.DateTo.Value.Date.AddDays(1));
            }

            return query.OrderByDescending(p => p.PaidAt);
        }

        public async Task<PaymentResponse> PayInCashAsync(PaymentRepairRequest request)
        {
            var (repair, amount) = await GetPayableRepairAsync(request.RepairId);
            return await SavePaymentAsync(repair, amount, PaymentMethod.Cash, null);
        }

        public async Task<PayPalOrderResponse> CreatePayPalOrderAsync(PaymentRepairRequest request)
        {
            EnsurePayPalIsConfigured();
            var (repair, amount) = await GetPayableRepairAsync(request.RepairId);

            var payPalAmount = ToEuro(amount);
            var (orderId, approvalUrl) = await _payPalClient.CreateOrderAsync(ReferenceOf(repair), payPalAmount, PayPalCurrency);

            return new PayPalOrderResponse
            {
                OrderId = orderId,
                ApprovalUrl = approvalUrl,
                Amount = amount,
                PayPalAmount = payPalAmount,
                PayPalCurrency = PayPalCurrency
            };
        }

        public async Task<PaymentResponse> CapturePayPalOrderAsync(PayPalCaptureRequest request)
        {
            EnsurePayPalIsConfigured();
            if (string.IsNullOrWhiteSpace(request.OrderId))
            {
                throw Failure(nameof(request.OrderId), Messages.PayPalOrderRequired);
            }

            var (repair, amount) = await GetPayableRepairAsync(request.RepairId);
            var capture = await _payPalClient.CaptureOrderAsync(request.OrderId.Trim());

            // The order must be the one created for this repair, for its full price.
            if (capture == null
                || capture.ReferenceId != ReferenceOf(repair)
                || capture.Currency != PayPalCurrency
                || capture.Amount != ToEuro(amount))
            {
                throw new ClientException(Messages.PayPalPaymentFailed);
            }

            return await SavePaymentAsync(repair, amount, PaymentMethod.PayPal, request.OrderId.Trim());
        }

        /// <summary>
        /// A finished, unpaid repair the signed-in user may pay (clients) or record a payment for (employees),
        /// with its price in KM.
        /// </summary>
        private async Task<(Repair Repair, decimal Amount)> GetPayableRepairAsync(int repairId)
        {
            if (repairId <= 0)
            {
                throw Failure(nameof(PaymentRepairRequest.RepairId), Messages.SelectRepair);
            }

            var repair = await _dbContext.Repairs
                .Include(r => r.Appointment)
                .Include(r => r.Parts)
                .FirstOrDefaultAsync(r => r.Id == repairId);

            var userId = _currentUser.GetUserId();
            var workshopId = IsClient ? null : await _dbContext.GetCurrentWorkshopIdAsync(_currentUser);
            var accessible = repair != null && (IsClient ? repair.Appointment.ClientId == userId : repair.Appointment.WorkshopId == workshopId);
            if (!accessible)
            {
                throw Failure(nameof(PaymentRepairRequest.RepairId), Messages.SelectedRepairNotFound);
            }

            if (repair!.Status != RepairStatus.Finished)
            {
                throw new ClientException(Messages.RepairNotFinishedForPayment);
            }
            if (await _dbContext.Payments.AnyAsync(p => p.RepairId == repairId))
            {
                throw new ClientException(Messages.RepairAlreadyPaid);
            }

            var amount = (repair.LabourPrice ?? 0) + repair.Parts.Sum(p => p.Quantity * p.UnitPrice);
            return (repair, amount);
        }

        private async Task<PaymentResponse> SavePaymentAsync(Repair repair, decimal amount, PaymentMethod method, string? payPalOrderId)
        {
            var payment = new Payment
            {
                RepairId = repair.Id,
                Amount = amount,
                Method = method,
                PayPalOrderId = payPalOrderId,
                PaidAt = DateTime.Now
            };
            _dbContext.Payments.Add(payment);
            _dbContext.Activities.Add(new Activity
            {
                WorkshopId = repair.Appointment.WorkshopId,
                Type = ActivityType.PaymentReceived,
                RepairId = repair.Id,
                Amount = amount,
                PaymentMethod = method
            });

            await _dbContext.SaveChangesAsync();
            return await GetByIdAsync(payment.Id);
        }

        private void EnsurePayPalIsConfigured()
        {
            if (!_payPalSettings.IsConfigured)
            {
                throw new ClientException(Messages.PayPalNotConfigured);
            }
        }

        private static decimal ToEuro(decimal amountKm)
        {
            return Math.Round(amountKm / KmPerEuro, 2, MidpointRounding.AwayFromZero);
        }

        private static string ReferenceOf(Repair repair)
        {
            return $"repair-{repair.Id}";
        }

        private static ValidationException Failure(string field, string message)
        {
            return new ValidationException(new[] { new ValidationFailure(field, message) });
        }
    }
}
