using ChangeOil.Model.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChangeOil.Services.Database
{
    /// <summary>
    /// Work on a vehicle in the workshop, opened from an appointment when the client brings the vehicle.
    /// The workshop, client and vehicle come from the appointment.
    /// </summary>
    public class Repair
    {
        [Key]
        public int Id { get; set; }

        /// <summary>One repair per appointment.</summary>
        public int AppointmentId { get; set; }

        public Appointment Appointment { get; set; } = null!;

        [Required]
        [MaxLength(1000)]
        public string ProblemDescription { get; set; } = string.Empty;

        public int EstimatedDaysMin { get; set; }

        public int EstimatedDaysMax { get; set; }

        public RepairStatus Status { get; set; } = RepairStatus.InProgress;

        [Column(TypeName = "decimal(10,2)")]
        public decimal? LabourPrice { get; set; }

        /// <summary>Local time of the workshop, like appointments.</summary>
        public DateTime StartedAt { get; set; }

        public DateTime? FinishedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public ICollection<RepairPart> Parts { get; set; } = new List<RepairPart>();

        public ReplacementVehicleReservation? ReplacementVehicleReservation { get; set; }

        public Payment? Payment { get; set; }
    }
}
