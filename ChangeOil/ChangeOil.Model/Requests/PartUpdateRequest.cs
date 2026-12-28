namespace ChangeOil.Model.Requests
{
    /// <summary>A new price applies to new repairs only; parts already used keep the price they were used at.</summary>
    public class PartUpdateRequest
    {
        public string Name { get; set; } = string.Empty;

        public string? PartNumber { get; set; }

        public decimal Price { get; set; }
    }
}
