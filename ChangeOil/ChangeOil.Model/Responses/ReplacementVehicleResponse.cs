namespace ChangeOil.Model.Responses
{
    public class ReplacementVehicleResponse
    {
        public int Id { get; set; }
        public int WorkshopId { get; set; }
        public string WorkshopName { get; set; } = string.Empty;
        public int VehicleBrandId { get; set; }
        public string VehicleBrandName { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string LicensePlate { get; set; } = string.Empty;
        public int FuelTypeId { get; set; }

        /// <summary>Fuel type in the language of the request.</summary>
        public string FuelTypeName { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? ImageBase64 { get; set; }

        /// <summary>Free today (the "Available" tab) or reserved (the "Busy" tab).</summary>
        public bool IsAvailable { get; set; }

        /// <summary>First day the vehicle is free again (today when it is available).</summary>
        public DateOnly AvailableFrom { get; set; }
    }
}
