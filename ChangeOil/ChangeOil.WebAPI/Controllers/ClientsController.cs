using ChangeOil.Model.Access;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>Clients of the employee's workshop with their contact data and repair history (desktop app).</summary>
[ApiController]
[Route("[controller]")]
[Authorization(RoleNames.Workshop)]
public class ClientsController : BaseReadController<ClientResponse, ClientSearch, IClientService>
{
    public ClientsController(IClientService service) : base(service)
    {
    }

    [HttpGet("{id}/History")]
    public async Task<ActionResult<ClientHistoryResponse>> GetHistory(int id)
    {
        return Ok(await _service.GetHistoryAsync(id));
    }
}
