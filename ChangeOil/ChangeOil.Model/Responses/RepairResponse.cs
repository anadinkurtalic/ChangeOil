using ChangeOil.Model.Enums;

namespace ChangeOil.Model.Responses
{
    public class RepairResponse
    {
        /// <summary>Also the repair number shown to the client, e.g. "Repair #125".</summary>
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public int WorkshopId { get; set; }
        public string WorkshopName { get; set; } = string.Empty;

        /// <summary>Empty for a client without an account.</summary>
        public int? ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string? ClientPhone { get; set; }
        public int? VehicleId { get; set; }
        public string VehicleName { get; set; } = string.Empty;
        public string? LicensePlate { get; set; }

        /// <summary>Service booked with the appointment, in the language of the request.</summary>
        public string ServiceName { get; set; } = string.Empty;
        public string ProblemDescription { get; set; } = string.Empty;
        public int EstimatedDaysMin { get; set; }
        public int EstimatedDaysMax { get; set; }
        public RepairStatus Status { get; set; }

        /// <summary>Set when the repair is finished.</summary>
        public decimal? LabourPrice { get; set; }

        public List<RepairPartResponse> Parts { get; set; } = new();

        /// <summary>Sum of the used parts.</summary>
        public decimal PartsPrice { get; set; }

        /// <summary>Labour price + parts; this is what the client pays.</summary>
        public decimal TotalPrice { get; set; }

        /// <summary>Replacement vehicle reserved for the time of the repair (empty when there is none).</summary>
        public int? ReplacementVehicleId { get; set; }
        public string? ReplacementVehicleName { get; set; }
        public string? ReplacementVehicleLicensePlate { get; set; }
        public string? ReplacementVehicleImageBase64 { get; set; }
        public DateOnly? ReplacementDateFrom { get; set; }

        /// <summary>The client returns the replacement vehicle on this day.</summary>
        public DateOnly? ReplacementDateTo { get; set; }

        /// <summary>The day the vehicle actually came back (empty while the client still has it).</summary>
        public DateOnly? ReplacementReturnedOn { get; set; }

        public bool IsPaid { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
        public DateTime? PaidAt { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
    }
}
