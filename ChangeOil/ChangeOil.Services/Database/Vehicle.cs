using System.ComponentModel.DataAnnotations;

namespace ChangeOil.Services.Database
{
    /// <summary>
    /// A client's car. Only its owner can add, change or delete it; workshops see it when they work on it.
    /// </summary>
    public class Vehicle
    {
        [Key]
        public int Id { get; set; }

        /// <summary>The client who owns the vehicle (always the signed-in client, never sent by the app).</summary>
        public int OwnerId { get; set; }

        public User Owner { get; set; } = null!;

        public int VehicleBrandId { get; set; }

        public VehicleBrand VehicleBrand { get; set; } = null!;

        /// <summary>Model name without the brand, e.g. "Golf 7".</summary>
        [Required]
        [MaxLength(50)]
        public string Model { get; set; } = string.Empty;

        /// <summary>Stored in upper case, e.g. "A12-B-345"; unique among all vehicles.</summary>
        [Required]
        [MaxLength(15)]
        public string LicensePlate { get; set; } = string.Empty;

        public int FuelTypeId { get; set; }

        public FuelType FuelType { get; set; } = null!;

        public int Year { get; set; }

        /// <summary>Photo of the vehicle shown on its card in the mobile app (optional).</summary>
        public string? ImageBase64 { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
