using ChangeOil.Model.Enums;

namespace ChangeOil.Model.SearchObjects
{
    public class RepairSearch : BaseSearchObject
    {
        /// <summary>The tab: in progress, waiting for parts or finished.</summary>
        public RepairStatus? Status { get; set; }

        /// <summary>Repairs started from this day on (inclusive).</summary>
        public DateTime? DateFrom { get; set; }

        /// <summary>Repairs started up to and including this day.</summary>
        public DateTime? DateTo { get; set; }

        /// <summary>Search by repair number, client, vehicle, license plate or problem (partial match, case-insensitive).</summary>
        public string? Text { get; set; }
    }
}
