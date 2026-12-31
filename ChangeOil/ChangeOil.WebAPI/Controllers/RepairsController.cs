using ChangeOil.Model.Access;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>
/// Workshop employees open and lead repairs of their workshop (desktop app); clients read the repairs of their
/// vehicles (mobile app). Repairs are never deleted.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorization(RoleNames.Client, RoleNames.Workshop)]
public class RepairsController
    : BaseCRUDController<RepairResponse, RepairSearch, RepairInsertRequest, RepairUpdateRequest, IRepairService>
{
    public RepairsController(IRepairService service) : base(service)
    {
    }

    [Authorization(RoleNames.Workshop)]
    public override Task<ActionResult<RepairResponse>> Create([FromBody] RepairInsertRequest request)
    {
        return base.Create(request);
    }

    [Authorization(RoleNames.Workshop)]
    public override Task<ActionResult<RepairResponse>> Update(int id, [FromBody] RepairUpdateRequest request)
    {
        return base.Update(id, request);
    }

    [Authorization(RoleNames.Workshop)]
    public override Task<IActionResult> Delete(int id)
    {
        return base.Delete(id);
    }

    [HttpPut("{id}/WaitForParts")]
    [Authorization(RoleNames.Workshop)]
    public async Task<ActionResult<RepairResponse>> WaitForParts(int id)
    {
        return Ok(await _service.WaitForPartsAsync(id));
    }

    [HttpPut("{id}/Resume")]
    [Authorization(RoleNames.Workshop)]
    public async Task<ActionResult<RepairResponse>> Resume(int id)
    {
        return Ok(await _service.ResumeAsync(id));
    }

    [HttpPut("{id}/Finish")]
    [Authorization(RoleNames.Workshop)]
    public async Task<ActionResult<RepairResponse>> Finish(int id, [FromBody] RepairFinishRequest request)
    {
        return Ok(await _service.FinishAsync(id, request));
    }

    [HttpPost("{id}/Parts")]
    [Authorization(RoleNames.Workshop)]
    public async Task<ActionResult<RepairResponse>> AddPart(int id, [FromBody] RepairPartInsertRequest request)
    {
        return Ok(await _service.AddPartAsync(id, request));
    }

    [HttpPost("{id}/ReplacementVehicle")]
    public async Task<ActionResult<RepairResponse>> ReserveReplacementVehicle(int id, [FromBody] ReplacementVehicleReservationRequest request)
    {
        return Ok(await _service.ReserveReplacementVehicleAsync(id, request));
    }

    [HttpDelete("{id}/ReplacementVehicle")]
    public async Task<ActionResult<RepairResponse>> CancelReplacementVehicle(int id)
    {
        return Ok(await _service.CancelReplacementVehicleAsync(id));
    }

    /// <summary>Reservations of other clients that an extension until <paramref name="dateTo"/> would cancel.</summary>
    [HttpGet("{id}/ReplacementVehicle/Conflicts")]
    [Authorization(RoleNames.Workshop)]
    public async Task<ActionResult<List<ReservationConflictResponse>>> GetExtensionConflicts(int id, [FromQuery] DateOnly dateTo)
    {
        return Ok(await _service.GetExtensionConflictsAsync(id, dateTo));
    }

    [HttpPut("{id}/ReplacementVehicle/Extend")]
    [Authorization(RoleNames.Workshop)]
    public async Task<ActionResult<ReplacementVehicleExtensionResponse>> ExtendReplacementVehicle(int id, [FromBody] ReplacementVehicleExtensionRequest request)
    {
        return Ok(await _service.ExtendReplacementVehicleAsync(id, request));
    }

    /// <summary>The workshop confirms that the client brought the replacement vehicle back today.</summary>
    [HttpPut("{id}/ReplacementVehicle/Return")]
    [Authorization(RoleNames.Workshop)]
    public async Task<ActionResult<RepairResponse>> ReturnReplacementVehicle(int id)
    {
        return Ok(await _service.ReturnReplacementVehicleAsync(id));
    }

    [HttpDelete("{id}/Parts/{repairPartId}")]
    [Authorization(RoleNames.Workshop)]
    public async Task<ActionResult<RepairResponse>> RemovePart(int id, int repairPartId)
    {
        return Ok(await _service.RemovePartAsync(id, repairPartId));
    }
}
