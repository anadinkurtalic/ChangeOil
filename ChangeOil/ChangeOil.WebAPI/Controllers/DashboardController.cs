using ChangeOil.Model.Access;
using ChangeOil.Model.Responses;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>Numbers for the dashboard of the employee's workshop (desktop app).</summary>
[Authorize]
[ApiController]
[Route("[controller]")]
[Authorization(RoleNames.Workshop)]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardResponse>> Get()
    {
        return Ok(await _service.GetAsync());
    }
}
