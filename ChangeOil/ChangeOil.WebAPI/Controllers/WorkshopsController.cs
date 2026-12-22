using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>
/// Workshops can be read by every signed-in user (search and map in the mobile app).
/// </summary>
[ApiController]
[Route("[controller]")]
public class WorkshopsController : BaseReadController<WorkshopResponse, WorkshopSearch, IWorkshopService>
{
    public WorkshopsController(IWorkshopService service) : base(service)
    {
    }
}
