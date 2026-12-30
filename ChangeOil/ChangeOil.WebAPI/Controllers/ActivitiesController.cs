using ChangeOil.Model.Access;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>Recent activities of the employee's workshop (dashboard of the desktop app).</summary>
[ApiController]
[Route("[controller]")]
[Authorization(RoleNames.Workshop)]
public class ActivitiesController : BaseReadController<ActivityResponse, ActivitySearch, IActivityService>
{
    public ActivitiesController(IActivityService service) : base(service)
    {
    }
}
