using System.ComponentModel.DataAnnotations;

namespace ChangeOil.Services.Database
{
    /// <summary>Reference data shown in English or Bosnian, depending on the language of the application.</summary>
    public class ServiceCategory
    {
        /// <summary>The seeded "Other" service; the note must then describe the work.</summary>
        public const int OtherId = 11;

        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string NameEn { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string NameBs { get; set; } = string.Empty;
    }
}
