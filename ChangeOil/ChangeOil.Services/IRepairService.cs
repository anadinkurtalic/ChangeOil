using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;

namespace ChangeOil.Services
{
    public interface IRepairService : IBaseCRUDService<RepairResponse, RepairSearch, RepairInsertRequest, RepairUpdateRequest>
    {
        /// <summary>In progress -> waiting for parts.</summary>
        Task<RepairResponse> WaitForPartsAsync(int id);

        /// <summary>Waiting for parts -> in progress (the parts arrived).</summary>
        Task<RepairResponse> ResumeAsync(int id);

        /// <summary>In progress -> finished, with the labour price set by the workshop.</summary>
        Task<RepairResponse> FinishAsync(int id, RepairFinishRequest request);
    }
}
