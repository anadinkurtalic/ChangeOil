namespace ChangeOil.Model.Requests
{
    /// <summary>A part used on a repair; adding a part that is already on the repair increases its quantity.</summary>
    public class RepairPartInsertRequest
    {
        public int PartId { get; set; }

        public int Quantity { get; set; } = 1;
    }
}
