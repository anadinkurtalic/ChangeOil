using ChangeOil.Model.Enums;

namespace ChangeOil.Model.Responses
{
    public class AppointmentResponse
    {
        public int Id { get; set; }
        public int WorkshopId { get; set; }
        public string WorkshopName { get; set; } = string.Empty;

        /// <summary>Empty for a client without an account.</summary>
        public int? ClientId { get; set; }

        /// <summary>Registered client's full name or the walk-in name.</summary>
        public string ClientName { get; set; } = string.Empty;
        public string? ClientPhone { get; set; }
        public int? VehicleId { get; set; }

        /// <summary>E.g. "Volkswagen Golf 7" or the walk-in description.</summary>
        public string VehicleName { get; set; } = string.Empty;
        public string? LicensePlate { get; set; }
        public int ServiceCategoryId { get; set; }

        /// <summary>Service in the language of the request.</summary>
        public string ServiceName { get; set; } = string.Empty;
        public DateTime StartsAt { get; set; }
        public string? Note { get; set; }
        public AppointmentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
