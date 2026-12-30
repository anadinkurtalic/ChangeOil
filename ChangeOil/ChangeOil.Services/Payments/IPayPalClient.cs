namespace ChangeOil.Services.Payments
{
    public interface IPayPalClient
    {
        /// <summary>Creates an order and returns its id and the page where the client approves it.</summary>
        Task<(string OrderId, string ApprovalUrl)> CreateOrderAsync(string referenceId, decimal amount, string currency);

        /// <summary>Takes the money of an approved order; null when PayPal did not complete the payment.</summary>
        Task<PayPalCapture?> CaptureOrderAsync(string orderId);
    }

    public record PayPalCapture(string ReferenceId, decimal Amount, string Currency);
}
