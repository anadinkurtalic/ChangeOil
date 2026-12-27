using ChangeOil.Model.Access;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>
/// Workshops can be read by every signed-in user (search and map in the mobile app);
/// only the platform administrator can add, change or deactivate them.
/// </summary>
[ApiController]
[Route("[controller]")]
public class WorkshopsController
    : BaseCRUDController<WorkshopResponse, WorkshopSearch, WorkshopInsertRequest, WorkshopUpdateRequest, IWorkshopService>
{
    public WorkshopsController(IWorkshopService service) : base(service)
    {
    }

    [Authorization(RoleNames.Admin)]
    public override Task<ActionResult<WorkshopResponse>> Create([FromBody] WorkshopInsertRequest request)
    {
        return base.Create(request);
    }

    [Authorization(RoleNames.Admin)]
    public override Task<ActionResult<WorkshopResponse>> Update(int id, [FromBody] WorkshopUpdateRequest request)
    {
        return base.Update(id, request);
    }

    [Authorization(RoleNames.Admin)]
    public override Task<IActionResult> Delete(int id)
    {
        return base.Delete(id);
    }
}
