namespace ChangeOil.Model.Requests
{
    /// <summary>Changes the description or the estimate of a repair that is not finished; the status has its own endpoints.</summary>
    public class RepairUpdateRequest
    {
        public string ProblemDescription { get; set; } = string.Empty;

        public int EstimatedDaysMin { get; set; }

        public int EstimatedDaysMax { get; set; }
    }
}
