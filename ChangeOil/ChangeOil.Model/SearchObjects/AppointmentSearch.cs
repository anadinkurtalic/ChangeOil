using ChangeOil.Model.Enums;

namespace ChangeOil.Model.SearchObjects
{
    public class AppointmentSearch : BaseSearchObject
    {
        public AppointmentStatus? Status { get; set; }

        /// <summary>Appointments from this day on (inclusive).</summary>
        public DateTime? DateFrom { get; set; }

        /// <summary>Appointments up to and including this day.</summary>
        public DateTime? DateTo { get; set; }

        /// <summary>Search by client name, vehicle or license plate (partial match, case-insensitive).</summary>
        public string? Text { get; set; }
    }
}
