namespace ChangeOil.Model.Responses
{
    public class RepairPartResponse
    {
        public int Id { get; set; }
        public int PartId { get; set; }
        public string PartName { get; set; } = string.Empty;
        public string? PartNumber { get; set; }
        public int Quantity { get; set; }

        /// <summary>Price of one piece at the time it was used.</summary>
        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
