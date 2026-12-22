namespace ChangeOil.Model.SearchObjects
{
    public class TagSearch : BaseSearchObject
    {
        /// <summary>Search by name (partial match, case-insensitive).</summary>
        public string? Name { get; set; }
    }
}
