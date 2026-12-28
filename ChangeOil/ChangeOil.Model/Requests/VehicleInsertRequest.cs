namespace ChangeOil.Model.Requests
{
    /// <summary>The owner is always the signed-in client, so it is not part of the request.</summary>
    public class VehicleInsertRequest
    {
        public int VehicleBrandId { get; set; }

        /// <summary>Model name without the brand, e.g. "Golf 7".</summary>
        public string Model { get; set; } = string.Empty;

        public string LicensePlate { get; set; } = string.Empty;

        public int FuelTypeId { get; set; }

        public int Year { get; set; }

        /// <summary>Optional photo (Base64); send null to remove it.</summary>
        public string? ImageBase64 { get; set; }
    }
}
