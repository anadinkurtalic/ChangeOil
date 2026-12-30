using ChangeOil.Model.Enums;

namespace ChangeOil.Model.SearchObjects
{
    public class PaymentSearch : BaseSearchObject
    {
        public PaymentMethod? Method { get; set; }

        /// <summary>Payments from this day on (inclusive).</summary>
        public DateTime? DateFrom { get; set; }

        /// <summary>Payments up to and including this day.</summary>
        public DateTime? DateTo { get; set; }
    }
}
