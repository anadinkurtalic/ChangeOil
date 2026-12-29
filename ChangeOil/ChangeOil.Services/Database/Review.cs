using System.ComponentModel.DataAnnotations;

namespace ChangeOil.Services.Database
{
    /// <summary>A client's rating of a finished repair; one review per repair.</summary>
    public class Review
    {
        [Key]
        public int Id { get; set; }

        public int RepairId { get; set; }

        public Repair Repair { get; set; } = null!;

        /// <summary>Copied from the repair, so the rating of a workshop is easy to calculate.</summary>
        public int WorkshopId { get; set; }

        public Workshop Workshop { get; set; } = null!;

        public int ClientId { get; set; }

        public User Client { get; set; } = null!;

        /// <summary>1 to 5 stars.</summary>
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
