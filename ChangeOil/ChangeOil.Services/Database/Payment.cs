using ChangeOil.Model.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChangeOil.Services.Database
{
    /// <summary>Payment of a finished repair (labour + parts), in cash at the workshop or with PayPal; one per repair.</summary>
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        public int RepairId { get; set; }

        public Repair Repair { get; set; } = null!;

        /// <summary>Amount in KM at the time of payment.</summary>
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        public PaymentMethod Method { get; set; }

        /// <summary>The captured PayPal order (PayPal payments only).</summary>
        [MaxLength(50)]
        public string? PayPalOrderId { get; set; }

        public DateTime PaidAt { get; set; }
    }
}
