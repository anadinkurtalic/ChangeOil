namespace ChangeOil.Model.Requests
{
    /// <summary>A vehicle of the signed-in employee's workshop that is lent to clients while their car is repaired.</summary>
    public class ReplacementVehicleInsertRequest
    {
        public int VehicleBrandId { get; set; }

        /// <summary>Model name without the brand, e.g. "Fabia".</summary>
        public string Model { get; set; } = string.Empty;

        public string LicensePlate { get; set; } = string.Empty;

        public int FuelTypeId { get; set; }

        public int Year { get; set; }

        /// <summary>Optional photo (Base64); send null to remove it.</summary>
        public string? ImageBase64 { get; set; }
    }
}
