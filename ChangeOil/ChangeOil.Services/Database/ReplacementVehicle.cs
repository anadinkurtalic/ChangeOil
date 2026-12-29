using System.ComponentModel.DataAnnotations;

namespace ChangeOil.Services.Database
{
    /// <summary>A car of a workshop's fleet, lent to clients while their own car is being repaired.</summary>
    public class ReplacementVehicle
    {
        [Key]
        public int Id { get; set; }

        public int WorkshopId { get; set; }

        public Workshop Workshop { get; set; } = null!;

        public int VehicleBrandId { get; set; }

        public VehicleBrand VehicleBrand { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string Model { get; set; } = string.Empty;

        /// <summary>Stored in upper case, e.g. "A55-M-101"; unique among replacement vehicles.</summary>
        [Required]
        [MaxLength(15)]
        public string LicensePlate { get; set; } = string.Empty;

        public int FuelTypeId { get; set; }

        public FuelType FuelType { get; set; } = null!;

        public int Year { get; set; }

        public string? ImageBase64 { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public ICollection<ReplacementVehicleReservation> Reservations { get; set; } = new List<ReplacementVehicleReservation>();
    }
}
