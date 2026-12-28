namespace ChangeOil.Model.Enums
{
    /// <summary>
    /// Pending -> Approved or Cancelled; Approved -> Completed or Cancelled.
    /// Completed and Cancelled are final.
    /// </summary>
    public enum AppointmentStatus
    {
        /// <summary>Booked by the client, waiting for the workshop.</summary>
        Pending = 0,

        /// <summary>Confirmed by the workshop.</summary>
        Approved = 1,

        /// <summary>The client came and the workshop opened a repair from the appointment.</summary>
        Completed = 2,

        Cancelled = 3
    }
}
