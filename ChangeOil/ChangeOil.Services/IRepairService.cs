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

        /// <summary>Adds a used part from the workshop's price list (or increases its quantity).</summary>
        Task<RepairResponse> AddPartAsync(int id, RepairPartInsertRequest request);

        /// <summary>Removes a part that was entered by mistake.</summary>
        Task<RepairResponse> RemovePartAsync(int id, int repairPartId);
    }
}
