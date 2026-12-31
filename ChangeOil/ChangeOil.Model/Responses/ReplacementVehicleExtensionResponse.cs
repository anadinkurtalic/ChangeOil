namespace ChangeOil.Model.Responses
{
    /// <summary>The extended repair and the reservations of other clients that were cancelled to make room for it.</summary>
    public class ReplacementVehicleExtensionResponse
    {
        public RepairResponse Repair { get; set; } = new();
        public List<ReservationConflictResponse> CancelledReservations { get; set; } = new();
    }
}
