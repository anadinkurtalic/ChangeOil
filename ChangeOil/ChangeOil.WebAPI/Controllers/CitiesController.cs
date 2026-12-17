using ChangeOil.Model.Access;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>
/// Cities can be read by every signed-in user (e.g. for dropdowns); only an administrator can change them.
/// </summary>
[ApiController]
[Route("[controller]")]
public class CitiesController
    : BaseCRUDController<CityResponse, CitySearch, CityInsertRequest, CityUpdateRequest, ICityService>
{
    public CitiesController(ICityService service) : base(service)
    {
    }

    [Authorization(RoleNames.Admin)]
    public override Task<ActionResult<CityResponse>> Create([FromBody] CityInsertRequest request)
    {
        return base.Create(request);
    }

    [Authorization(RoleNames.Admin)]
    public override Task<ActionResult<CityResponse>> Update(int id, [FromBody] CityUpdateRequest request)
    {
        return base.Update(id, request);
    }

    [Authorization(RoleNames.Admin)]
    public override Task<IActionResult> Delete(int id)
    {
        return base.Delete(id);
    }
}
