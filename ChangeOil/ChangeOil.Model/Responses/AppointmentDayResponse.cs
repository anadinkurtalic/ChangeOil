namespace ChangeOil.Model.Responses
{
    /// <summary>A day in the booking calendar: green when it has at least one free slot, red otherwise.</summary>
    public class AppointmentDayResponse
    {
        public DateOnly Date { get; set; }
        public bool IsAvailable { get; set; }
    }
}
