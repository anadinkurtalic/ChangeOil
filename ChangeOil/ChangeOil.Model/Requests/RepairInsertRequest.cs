namespace ChangeOil.Model.Requests
{
    /// <summary>Opens a repair when the client brings the vehicle for an approved appointment.</summary>
    public class RepairInsertRequest
    {
        public int AppointmentId { get; set; }

        /// <summary>What has to be repaired, e.g. "Does not start when cold".</summary>
        public string ProblemDescription { get; set; } = string.Empty;

        /// <summary>Estimated duration in days, e.g. 3-4.</summary>
        public int EstimatedDaysMin { get; set; }

        public int EstimatedDaysMax { get; set; }
    }
}
