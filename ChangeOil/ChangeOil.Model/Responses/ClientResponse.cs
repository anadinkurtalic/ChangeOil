namespace ChangeOil.Model.Responses
{
    /// <summary>A client of the employee's workshop (a registered user with at least one appointment there).</summary>
    public class ClientResponse
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public int VehicleCount { get; set; }

        /// <summary>Repairs done in this workshop.</summary>
        public int RepairCount { get; set; }

        /// <summary>The first and the last appointment in this workshop.</summary>
        public DateTime? FirstVisitAt { get; set; }
        public DateTime? LastVisitAt { get; set; }

        /// <summary>Paid to this workshop, in KM.</summary>
        public decimal TotalPaid { get; set; }
    }
}
