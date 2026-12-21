using ChangeOil.Model.Access;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>
/// Vehicle brands can be read by every signed-in user (e.g. for dropdowns); only an administrator can change them.
/// </summary>
[ApiController]
[Route("[controller]")]
public class VehicleBrandsController
    : BaseCRUDController<VehicleBrandResponse, VehicleBrandSearch, VehicleBrandInsertRequest, VehicleBrandUpdateRequest, IVehicleBrandService>
{
    public VehicleBrandsController(IVehicleBrandService service) : base(service)
    {
    }

    [Authorization(RoleNames.Admin)]
    public override Task<ActionResult<VehicleBrandResponse>> Create([FromBody] VehicleBrandInsertRequest request)
    {
        return base.Create(request);
    }

    [Authorization(RoleNames.Admin)]
    public override Task<ActionResult<VehicleBrandResponse>> Update(int id, [FromBody] VehicleBrandUpdateRequest request)
    {
        return base.Update(id, request);
    }

    [Authorization(RoleNames.Admin)]
    public override Task<IActionResult> Delete(int id)
    {
        return base.Delete(id);
    }
}
