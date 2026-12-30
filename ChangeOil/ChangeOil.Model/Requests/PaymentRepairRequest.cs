namespace ChangeOil.Model.Requests
{
    /// <summary>The repair to pay; the amount is always calculated by the API (labour + parts).</summary>
    public class PaymentRepairRequest
    {
        public int RepairId { get; set; }
    }
}
