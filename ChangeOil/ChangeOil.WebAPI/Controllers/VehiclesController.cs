using ChangeOil.Model.Access;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>
/// Clients manage their own vehicles (mobile app). Workshop employees can read vehicles, because they
/// need them for appointments and repairs. The platform administrator has no access to client vehicles.
/// </summary>
[ApiController]
[Route("[controller]")]
public class VehiclesController
    : BaseCRUDController<VehicleResponse, VehicleSearch, VehicleInsertRequest, VehicleUpdateRequest, IVehicleService>
{
    public VehiclesController(IVehicleService service) : base(service)
    {
    }

    [Authorization(RoleNames.Client, RoleNames.Workshop)]
    public override Task<PageResult<VehicleResponse>> GetAll([FromQuery] VehicleSearch? search)
    {
        return base.GetAll(search);
    }

    [Authorization(RoleNames.Client, RoleNames.Workshop)]
    public override Task<ActionResult<VehicleResponse>> GetById(int id)
    {
        return base.GetById(id);
    }

    [Authorization(RoleNames.Client)]
    public override Task<ActionResult<VehicleResponse>> Create([FromBody] VehicleInsertRequest request)
    {
        return base.Create(request);
    }

    [Authorization(RoleNames.Client)]
    public override Task<ActionResult<VehicleResponse>> Update(int id, [FromBody] VehicleUpdateRequest request)
    {
        return base.Update(id, request);
    }

    [Authorization(RoleNames.Client)]
    public override Task<IActionResult> Delete(int id)
    {
        return base.Delete(id);
    }
}
