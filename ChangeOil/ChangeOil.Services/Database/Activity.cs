using ChangeOil.Model.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChangeOil.Services.Database
{
    /// <summary>
    /// An event in a workshop (booking, cancellation, finished repair, payment, review). The data needed for the text is
    /// stored with the event, and the text itself is built in the language of the request when the list is read.
    /// </summary>
    public class Activity
    {
        [Key]
        public int Id { get; set; }

        public int WorkshopId { get; set; }

        public Workshop Workshop { get; set; } = null!;

        public ActivityType Type { get; set; }

        [MaxLength(100)]
        public string? ClientName { get; set; }

        [MaxLength(100)]
        public string? VehicleName { get; set; }

        public int? RepairId { get; set; }

        public DateTime? AppointmentStartsAt { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Amount { get; set; }

        public PaymentMethod? PaymentMethod { get; set; }

        public int? Rating { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
