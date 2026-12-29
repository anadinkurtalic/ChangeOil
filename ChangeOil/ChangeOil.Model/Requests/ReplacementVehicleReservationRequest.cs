namespace ChangeOil.Model.Requests
{
    /// <summary>Reserves a replacement vehicle of the repair's workshop for the time of the repair.</summary>
    public class ReplacementVehicleReservationRequest
    {
        public int ReplacementVehicleId { get; set; }

        /// <summary>Pick-up day.</summary>
        public DateOnly DateFrom { get; set; }

        /// <summary>Return day (inclusive).</summary>
        public DateOnly DateTo { get; set; }
    }
}
