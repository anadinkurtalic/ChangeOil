using ChangeOil.Model.Enums;

namespace ChangeOil.Model.Responses
{
    public class PaymentResponse
    {
        public int Id { get; set; }
        public int RepairId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string VehicleName { get; set; } = string.Empty;

        /// <summary>Amount in KM.</summary>
        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; }
        public string? PayPalOrderId { get; set; }
        public DateTime PaidAt { get; set; }
    }
}
