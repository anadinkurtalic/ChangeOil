using ChangeOil.Model.Access;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>
/// Workshop employees manage the fleet of their workshop (desktop app); clients browse available and busy
/// vehicles of a workshop (mobile app).
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorization(RoleNames.Client, RoleNames.Workshop)]
public class ReplacementVehiclesController
    : BaseCRUDController<ReplacementVehicleResponse, ReplacementVehicleSearch, ReplacementVehicleInsertRequest, ReplacementVehicleUpdateRequest, IReplacementVehicleService>
{
    public ReplacementVehiclesController(IReplacementVehicleService service) : base(service)
    {
    }

    [Authorization(RoleNames.Workshop)]
    public override Task<ActionResult<ReplacementVehicleResponse>> Create([FromBody] ReplacementVehicleInsertRequest request)
    {
        return base.Create(request);
    }

    [Authorization(RoleNames.Workshop)]
    public override Task<ActionResult<ReplacementVehicleResponse>> Update(int id, [FromBody] ReplacementVehicleUpdateRequest request)
    {
        return base.Update(id, request);
    }

    [Authorization(RoleNames.Workshop)]
    public override Task<IActionResult> Delete(int id)
    {
        return base.Delete(id);
    }
}
