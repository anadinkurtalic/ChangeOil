namespace ChangeOil.Model.Responses
{
    /// <summary>A reservation of another client that an extension would cancel.</summary>
    public class ReservationConflictResponse
    {
        public int RepairId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public DateOnly DateFrom { get; set; }
        public DateOnly DateTo { get; set; }
    }
}
