namespace ChangeOil.Model.Responses
{
    public class WorkshopResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Address { get; set; } = string.Empty;
        public int CityId { get; set; }
        public string CityName { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public TimeOnly OpensAt { get; set; }
        public TimeOnly ClosesAt { get; set; }
        public bool IsActive { get; set; }
        public List<TagResponse> Tags { get; set; } = new();
        public List<ServiceCategoryResponse> Services { get; set; } = new();

        /// <summary>Average number of stars, rounded to one decimal (0 when there are no reviews).</summary>
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }

        /// <summary>Distance from the client's position in km, when the search gives one.</summary>
        public double? DistanceKm { get; set; }
    }
}
