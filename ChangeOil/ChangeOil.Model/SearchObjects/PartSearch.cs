namespace ChangeOil.Model.SearchObjects
{
    public class PartSearch : BaseSearchObject
    {
        /// <summary>Search by name or part number (partial match, case-insensitive).</summary>
        public string? Text { get; set; }
    }
}
