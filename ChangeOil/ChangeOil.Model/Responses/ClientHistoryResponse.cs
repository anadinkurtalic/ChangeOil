namespace ChangeOil.Model.Responses
{
    /// <summary>A client's contact data and, for each of their vehicles, the repairs done in the employee's workshop.</summary>
    public class ClientHistoryResponse
    {
        public ClientResponse Client { get; set; } = new();
        public List<ClientVehicleHistoryResponse> Vehicles { get; set; } = new();
    }
}
