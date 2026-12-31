namespace ChangeOil.Model.SearchObjects
{
    public class ReviewSearch : BaseSearchObject
    {
        /// <summary>Reviews of this workshop; used by clients (employees always get the reviews of their workshop).</summary>
        public int? WorkshopId { get; set; }

        /// <summary>Only reviews with this number of stars.</summary>
        public int? Rating { get; set; }

        /// <summary>Search by the client's name or in the comments (partial match, case-insensitive).</summary>
        public string? Text { get; set; }
    }
}
