namespace ChangeOil.Model.SearchObjects
{
    public class ServiceCategorySearch : BaseSearchObject
    {
        /// <summary>Search by name (partial match, case-insensitive).</summary>
        public string? Name { get; set; }
    }
}
