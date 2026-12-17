using System.ComponentModel.DataAnnotations;

namespace ChangeOil.Services.Database
{
    public class City
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public int CountryId { get; set; }

        public Country Country { get; set; } = null!;
    }
}
