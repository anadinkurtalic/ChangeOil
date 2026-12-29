namespace ChangeOil.Model.Responses
{
    public class ReviewResponse
    {
        public int Id { get; set; }
        public int RepairId { get; set; }
        public int WorkshopId { get; set; }
        public string WorkshopName { get; set; } = string.Empty;
        public int ClientId { get; set; }

        /// <summary>First name and the initial of the last name, e.g. "Amra H.".</summary>
        public string ClientName { get; set; } = string.Empty;

        /// <summary>Service of the reviewed repair, in the language of the request.</summary>
        public string ServiceName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
