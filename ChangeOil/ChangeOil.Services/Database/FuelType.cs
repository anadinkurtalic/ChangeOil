using System.ComponentModel.DataAnnotations;

namespace ChangeOil.Services.Database
{
    public class FuelType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
