using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChangeOil.Services.Database
{
    /// <summary>A part used on a repair. The price is copied, so a later change of the price list does not change past repairs.</summary>
    public class RepairPart
    {
        [Key]
        public int Id { get; set; }

        public int RepairId { get; set; }

        public Repair Repair { get; set; } = null!;

        public int PartId { get; set; }

        public Part Part { get; set; } = null!;

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }
    }
}
