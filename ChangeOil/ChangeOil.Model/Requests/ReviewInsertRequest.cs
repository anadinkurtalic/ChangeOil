namespace ChangeOil.Model.Requests
{
    /// <summary>A client rates a finished repair of their own vehicle.</summary>
    public class ReviewInsertRequest
    {
        public int RepairId { get; set; }

        /// <summary>1 to 5 stars.</summary>
        public int Rating { get; set; }

        /// <summary>Optional: the experience with the service and the mechanics.</summary>
        public string? Comment { get; set; }
    }
}
