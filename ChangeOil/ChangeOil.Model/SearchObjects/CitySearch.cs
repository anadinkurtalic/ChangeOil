namespace ChangeOil.Model.SearchObjects
{
    public class CitySearch : BaseSearchObject
    {
        /// <summary>Search by name (partial match, case-insensitive).</summary>
        public string? Name { get; set; }

        /// <summary>Only cities of the given country.</summary>
        public int? CountryId { get; set; }
    }
}
