using System.ComponentModel.DataAnnotations;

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

        public DateOnly DateTo { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
