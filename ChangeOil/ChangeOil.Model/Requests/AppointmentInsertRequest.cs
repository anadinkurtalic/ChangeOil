namespace ChangeOil.Model.Requests
{
    /// <summary>
    /// A client books with one of their vehicles. A workshop employee enters an appointment for their own workshop,
    /// either for a vehicle of a registered client or, for a client without an account, with the walk-in fields.
    /// </summary>
    public class AppointmentInsertRequest
    {
        /// <summary>Required for clients; ignored for workshop employees (their own workshop is used).</summary>
        public int? WorkshopId { get; set; }

        public int ServiceCategoryId { get; set; }

        /// <summary>Start of the appointment; must be one of the free slots of the workshop.</summary>
        public DateTime StartsAt { get; set; }

        public int? VehicleId { get; set; }

        public string? Note { get; set; }

        /// <summary>Client without an account (only workshop employees, when no vehicle is selected).</summary>
        public string? WalkInCustomerName { get; set; }

        public string? WalkInCustomerPhone { get; set; }

        /// <summary>E.g. "Opel Astra".</summary>
        public string? WalkInVehicleDescription { get; set; }

        /// <summary>E.g. "A11-B-111".</summary>
        public string? WalkInLicensePlate { get; set; }
    }
}
