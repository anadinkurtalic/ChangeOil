namespace ChangeOil.Model.Responses
{
    /// <summary>A PayPal order the client approves on the PayPal page.</summary>
    public class PayPalOrderResponse
    {
        public string OrderId { get; set; } = string.Empty;

        /// <summary>The PayPal page the mobile app opens.</summary>
        public string ApprovalUrl { get; set; } = string.Empty;

        /// <summary>Price of the repair in KM, as the client sees it in the app.</summary>
        public decimal Amount { get; set; }

        /// <summary>PayPal does not support KM, so the order is in euros (1 EUR = 1.95583 KM).</summary>
        public decimal PayPalAmount { get; set; }
        public string PayPalCurrency { get; set; } = string.Empty;
    }
}
