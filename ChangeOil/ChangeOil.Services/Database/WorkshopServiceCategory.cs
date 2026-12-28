namespace ChangeOil.Services.Database
{
    /// <summary>
    /// A service a workshop offers (e.g. oil change, major service, brakes). Clients choose one of them when they
    /// book an appointment. There is no fixed price: the workshop sets the price of the work on the repair when it is done.
    /// </summary>
    public class WorkshopServiceCategory
    {
        public int WorkshopId { get; set; }

        public Workshop Workshop { get; set; } = null!;

        public int ServiceCategoryId { get; set; }

        public ServiceCategory ServiceCategory { get; set; } = null!;
    }
}
