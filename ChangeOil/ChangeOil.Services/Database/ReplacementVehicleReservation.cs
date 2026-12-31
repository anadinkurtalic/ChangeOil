using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChangeOil.Services.Database
{
    /// <summary>A replacement vehicle lent for the time of a repair, from the pick-up day to the return day (inclusive).</summary>
    public class ReplacementVehicleReservation
    {
        [Key]
        public int Id { get; set; }

        public int ReplacementVehicleId { get; set; }

        public ReplacementVehicle ReplacementVehicle { get; set; } = null!;

        /// <summary>One replacement vehicle per repair.</summary>
        public int RepairId { get; set; }

        public Repair Repair { get; set; } = null!;

        public DateOnly DateFrom { get; set; }

        /// <summary>The agreed return day (inclusive); an extension moves it.</summary>
        public DateOnly DateTo { get; set; }

        /// <summary>
        /// The day the client brought the vehicle back, confirmed by the workshop. From that day on the vehicle is free again,
        /// even when it was agreed for longer; the agreed return day stays as history.
        /// </summary>
        public DateOnly? ReturnedOn { get; set; }

        /// <summary>The last day the vehicle is really taken (the day before it came back, or the agreed return day).</summary>
        [NotMapped]
        public DateOnly LastDay => ReturnedOn?.AddDays(-1) ?? DateTo;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
