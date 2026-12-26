using System.ComponentModel.DataAnnotations;

namespace ChangeOil.Services.Database
{
    /// <summary>Reference data shown in English or Bosnian, depending on the language of the application.</summary>
    public class Country
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string NameEn { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string NameBs { get; set; } = string.Empty;

        public ICollection<City> Cities { get; set; } = new List<City>();
    }
}
