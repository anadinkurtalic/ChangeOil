namespace ChangeOil.Model.Responses
{
    public class ClientVehicleHistoryResponse
    {
        public int VehicleId { get; set; }

        /// <summary>E.g. "Volkswagen Golf 7".</summary>
        public string VehicleName { get; set; } = string.Empty;
        public string LicensePlate { get; set; } = string.Empty;
        public int Year { get; set; }
        public string FuelTypeName { get; set; } = string.Empty;

        /// <summary>Newest first.</summary>
        public List<ClientRepairHistoryResponse> Repairs { get; set; } = new();
    }
}
