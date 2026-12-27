namespace ChangeOil.Model.Requests
{
    public class WorkshopInsertRequest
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

        public WorkshopEmployeeRequest Employee { get; set; } = new();
    }
}
