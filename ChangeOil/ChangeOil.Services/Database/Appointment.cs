using ChangeOil.Model.Enums;
using System.ComponentModel.DataAnnotations;

namespace ChangeOil.Services.Database
{
    /// <summary>
    /// A booked visit to a workshop. Booked by a client in the mobile app, or entered by the workshop when a client
    /// calls or comes in person. A client without an account is described by the walk-in fields.
    /// </summary>
    public class Appointment
    {
        [Key]
        public int Id { get; set; }

        public int WorkshopId { get; set; }

        public Workshop Workshop { get; set; } = null!;

        public int? ClientId { get; set; }

        public User? Client { get; set; }

        public int? VehicleId { get; set; }

        public Vehicle? Vehicle { get; set; }

        public int ServiceCategoryId { get; set; }

        public ServiceCategory ServiceCategory { get; set; } = null!;

        /// <summary>Local time of the workshop; every appointment takes one one-hour slot.</summary>
        public DateTime StartsAt { get; set; }

        [MaxLength(500)]
        public string? Note { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

        [MaxLength(100)]
        public string? WalkInCustomerName { get; set; }

        [MaxLength(20)]
        public string? WalkInCustomerPhone { get; set; }

        /// <summary>E.g. "Opel Astra" (without the license plate).</summary>
        [MaxLength(100)]
        public string? WalkInVehicleDescription { get; set; }

        /// <summary>Stored like the plates of registered vehicles, e.g. "A11-B-111".</summary>
        [MaxLength(15)]
        public string? WalkInLicensePlate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
