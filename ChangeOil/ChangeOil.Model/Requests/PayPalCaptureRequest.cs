namespace ChangeOil.Model.Requests
{
    /// <summary>Completes a PayPal payment after the client approved the order on the PayPal page.</summary>
    public class PayPalCaptureRequest
    {
        public int RepairId { get; set; }

        /// <summary>The order returned by "PayPal/Order".</summary>
        public string OrderId { get; set; } = string.Empty;
    }
}
