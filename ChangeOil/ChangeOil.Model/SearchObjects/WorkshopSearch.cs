namespace ChangeOil.Model.SearchObjects
{
    public class WorkshopSearch : BaseSearchObject
    {
        /// <summary>Search by name (partial match, case-insensitive).</summary>
        public string? Name { get; set; }

        /// <summary>Only workshops in the given city.</summary>
        public int? CityId { get; set; }

        /// <summary>Only workshops that have the given tag.</summary>
        public int? TagId { get; set; }

        /// <summary>Only workshops that offer the given service.</summary>
        public int? ServiceCategoryId { get; set; }

        /// <summary>Active or inactive workshops; used only by the platform administrator (others always see active ones).</summary>
        public bool? IsActive { get; set; }
    }
}
