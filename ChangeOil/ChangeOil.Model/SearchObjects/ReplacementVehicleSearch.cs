namespace ChangeOil.Model.SearchObjects
{
    public class ReplacementVehicleSearch : BaseSearchObject
    {
        /// <summary>The fleet of this workshop; used by clients (employees always get their own fleet).</summary>
        public int? WorkshopId { get; set; }

        /// <summary>Search by brand, model or license plate (partial match, case-insensitive).</summary>
        public string? Text { get; set; }

        /// <summary>Only vehicles that are free today (true) or reserved today (false).</summary>
        public bool? IsAvailable { get; set; }
    }
}
