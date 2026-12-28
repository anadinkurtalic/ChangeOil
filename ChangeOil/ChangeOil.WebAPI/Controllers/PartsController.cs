using ChangeOil.Model.Access;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>Every workshop keeps its own price list of parts (desktop app).</summary>
[ApiController]
[Route("[controller]")]
[Authorization(RoleNames.Workshop)]
public class PartsController
    : BaseCRUDController<PartResponse, PartSearch, PartInsertRequest, PartUpdateRequest, IPartService>
{
    public PartsController(IPartService service) : base(service)
    {
    }
}
