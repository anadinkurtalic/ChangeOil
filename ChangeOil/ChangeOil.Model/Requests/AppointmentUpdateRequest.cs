namespace ChangeOil.Model.Requests
{
    /// <summary>The workshop reschedules an appointment or changes its service; the status has its own endpoints.</summary>
    public class AppointmentUpdateRequest
    {
        public int ServiceCategoryId { get; set; }

        public DateTime StartsAt { get; set; }

        public string? Note { get; set; }
    }
}
