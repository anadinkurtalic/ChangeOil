using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;

namespace ChangeOil.Services
{
    public interface IClientService : IBaseReadService<ClientResponse, ClientSearch>
    {
        /// <summary>The client's vehicles with the repairs done in the employee's workshop.</summary>
        Task<ClientHistoryResponse> GetHistoryAsync(int clientId);
    }
}
