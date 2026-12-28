namespace ChangeOil.Model.Requests
{
    /// <summary>A part in the price list of the signed-in employee's workshop.</summary>
    public class PartInsertRequest
    {
        public string Name { get; set; } = string.Empty;

        /// <summary>Optional catalogue number of the manufacturer, e.g. "1K0615301AA".</summary>
        public string? PartNumber { get; set; }

        /// <summary>Price of one piece in KM.</summary>
        public decimal Price { get; set; }
    }
}
