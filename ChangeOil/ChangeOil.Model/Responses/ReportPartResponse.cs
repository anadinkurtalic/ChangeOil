namespace ChangeOil.Model.Responses
{
    public class ReportPartResponse
    {
        public string PartName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Amount { get; set; }
    }
}
