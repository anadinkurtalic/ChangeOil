namespace ChangeOil.Model.Responses
{
    /// <summary>A one-hour slot of a day: green when free, red when booked or already in the past.</summary>
    public class AppointmentSlotResponse
    {
        public DateTime StartsAt { get; set; }
        public bool IsAvailable { get; set; }
    }
}
