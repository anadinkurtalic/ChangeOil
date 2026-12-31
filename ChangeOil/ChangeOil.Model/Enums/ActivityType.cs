namespace ChangeOil.Model.Enums
{
    /// <summary>Events shown in the list of recent activities of a workshop.</summary>
    public enum ActivityType
    {
        AppointmentBooked = 0,
        AppointmentCancelled = 1,
        RepairFinished = 2,
        PaymentReceived = 3,
        ReviewAdded = 4,

        /// <summary>A reservation was cancelled because the vehicle stays longer with another client.</summary>
        ReplacementReservationCancelled = 5
    }
}
