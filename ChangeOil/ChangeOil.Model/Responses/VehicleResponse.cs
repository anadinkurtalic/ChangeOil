namespace ChangeOil.Model.Responses
{
    public class VehicleResponse
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public string OwnerFirstName { get; set; } = string.Empty;
        public string OwnerLastName { get; set; } = string.Empty;
        public int VehicleBrandId { get; set; }
        public string VehicleBrandName { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string LicensePlate { get; set; } = string.Empty;
        public int FuelTypeId { get; set; }

        /// <summary>Fuel type in the language of the request.</summary>
        public string FuelTypeName { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? ImageBase64 { get; set; }
    }
}
