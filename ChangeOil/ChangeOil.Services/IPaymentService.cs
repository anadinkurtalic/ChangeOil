using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;

namespace ChangeOil.Services
{
    public interface IPaymentService : IBaseReadService<PaymentResponse, PaymentSearch>
    {
        /// <summary>The workshop records that the client paid in cash.</summary>
        Task<PaymentResponse> PayInCashAsync(PaymentRepairRequest request);

        /// <summary>Creates a PayPal order for the client's finished repair.</summary>
        Task<PayPalOrderResponse> CreatePayPalOrderAsync(PaymentRepairRequest request);

        /// <summary>Takes the money of the approved PayPal order and records the payment.</summary>
        Task<PaymentResponse> CapturePayPalOrderAsync(PayPalCaptureRequest request);
    }
}
