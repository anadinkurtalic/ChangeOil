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

        /// <summary>
        /// Reserves a replacement vehicle of the repair's workshop. The workshop can assign one to any open repair;
        /// a client can reserve one for their repair when it is estimated to take longer than 3 days.
        /// </summary>
        Task<RepairResponse> ReserveReplacementVehicleAsync(int id, ReplacementVehicleReservationRequest request);

        /// <summary>Cancels a reservation that has not started yet (a started one is returned instead).</summary>
        Task<RepairResponse> CancelReplacementVehicleAsync(int id);

        /// <summary>Reservations of other clients that extending the reservation until <paramref name="dateTo"/> would cancel.</summary>
        Task<List<ReservationConflictResponse>> GetExtensionConflictsAsync(int id, DateOnly dateTo);

        /// <summary>
        /// Moves the return day of the replacement vehicle later. A later reservation of another client that has not started yet
        /// gives way: it is cancelled and recorded as an activity, so the workshop assigns that client another vehicle.
        /// </summary>
        Task<ReplacementVehicleExtensionResponse> ExtendReplacementVehicleAsync(int id, ReplacementVehicleExtensionRequest request);

        /// <summary>The workshop confirms that the client brought the vehicle back today; it is free again from today.</summary>
        Task<RepairResponse> ReturnReplacementVehicleAsync(int id);
    }
}
