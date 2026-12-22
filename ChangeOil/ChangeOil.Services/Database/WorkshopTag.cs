namespace ChangeOil.Services.Database
{
    /// <summary>
    /// Connects a workshop with its tags (brands it specialises in, main services, price range).
    /// The tags are the input of the content-based recommender.
    /// </summary>
    public class WorkshopTag
    {
        public int WorkshopId { get; set; }

        public Workshop Workshop { get; set; } = null!;

        public int TagId { get; set; }

        public Tag Tag { get; set; } = null!;
    }
}
