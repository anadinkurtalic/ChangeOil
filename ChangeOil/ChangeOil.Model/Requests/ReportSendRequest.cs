namespace ChangeOil.Model.Requests
{
    /// <summary>Sends the business report for the period to the accountant's email address.</summary>
    public class ReportSendRequest
    {
        public DateOnly DateFrom { get; set; }
        public DateOnly DateTo { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}
