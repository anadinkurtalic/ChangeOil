namespace ChangeOil.Model.Requests
{
    public class WorkshopUpdateRequest
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string Address { get; set; } = string.Empty;

        public int CityId { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public string PhoneNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public TimeOnly OpensAt { get; set; }

        public TimeOnly ClosesAt { get; set; }

        public List<int> TagIds { get; set; } = new();

        /// <summary>Services the workshop offers; clients choose one of them when booking.</summary>
        public List<int> ServiceCategoryIds { get; set; } = new();

        /// <summary>An inactive workshop is hidden in the mobile app and its employees cannot sign in.</summary>
        public bool IsActive { get; set; } = true;
    }
}
