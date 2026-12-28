namespace ChangeOil.Model.SearchObjects
{
    public class VehicleSearch : BaseSearchObject
    {
        /// <summary>Search by brand, model or license plate (partial match, case-insensitive).</summary>
        public string? Text { get; set; }

        /// <summary>Only vehicles of the given client; ignored for clients, who always get their own vehicles.</summary>
        public int? OwnerId { get; set; }
    }
}
