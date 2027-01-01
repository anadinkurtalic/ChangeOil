using System.ComponentModel.DataAnnotations;

namespace ChangeOil.Services.Database
{
    /// <summary>
    /// A car repair shop. Clients book appointments here; every administrator belongs to one workshop
    /// and only manages its data.
    /// </summary>
    public class Workshop
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        public int CityId { get; set; }

        public City City { get; set; } = null!;

        /// <summary>GPS position, used for the map and the distance to the client.</summary>
        public double Latitude { get; set; }

        public double Longitude { get; set; }

        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        /// <summary>The accountant's address the business reports were last sent to.</summary>
        [MaxLength(100)]
        public string? AccountantEmail { get; set; }

        /// <summary>Working hours, used to offer free appointment slots.</summary>
        public TimeOnly OpensAt { get; set; }

        public TimeOnly ClosesAt { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<WorkshopTag> WorkshopTags { get; set; } = new List<WorkshopTag>();

        public ICollection<WorkshopServiceCategory> WorkshopServiceCategories { get; set; } = new List<WorkshopServiceCategory>();

        public ICollection<User> Administrators { get; set; } = new List<User>();

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
