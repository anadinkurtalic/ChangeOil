namespace ChangeOil.Model.Responses
{
    public class ReportServiceResponse
    {
        /// <summary>In the language of the request.</summary>
        public string ServiceName { get; set; } = string.Empty;
        public int Repairs { get; set; }
        public decimal Amount { get; set; }
    }
}
