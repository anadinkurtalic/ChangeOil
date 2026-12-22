using ChangeOil.Model.Access;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>
/// Tags can be read by every signed-in user (e.g. for dropdowns); only an administrator can change them.
/// </summary>
[ApiController]
[Route("[controller]")]
public class TagsController
    : BaseCRUDController<TagResponse, TagSearch, TagInsertRequest, TagUpdateRequest, ITagService>
{
    public TagsController(ITagService service) : base(service)
    {
    }

    [Authorization(RoleNames.Admin)]
    public override Task<ActionResult<TagResponse>> Create([FromBody] TagInsertRequest request)
    {
        return base.Create(request);
    }

    [Authorization(RoleNames.Admin)]
    public override Task<ActionResult<TagResponse>> Update(int id, [FromBody] TagUpdateRequest request)
    {
        return base.Update(id, request);
    }

    [Authorization(RoleNames.Admin)]
    public override Task<IActionResult> Delete(int id)
    {
        return base.Delete(id);
    }
}
