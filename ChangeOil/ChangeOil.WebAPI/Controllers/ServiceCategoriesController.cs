using ChangeOil.Model.Access;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>
/// Service categories can be read by every signed-in user (e.g. for dropdowns); only an administrator can change them.
/// </summary>
[ApiController]
[Route("[controller]")]
public class ServiceCategoriesController
    : BaseCRUDController<ServiceCategoryResponse, ServiceCategorySearch, ServiceCategoryInsertRequest, ServiceCategoryUpdateRequest, IServiceCategoryService>
{
    public ServiceCategoriesController(IServiceCategoryService service) : base(service)
    {
    }

    [Authorization(RoleNames.Admin)]
    public override Task<ActionResult<ServiceCategoryResponse>> Create([FromBody] ServiceCategoryInsertRequest request)
    {
        return base.Create(request);
    }

    [Authorization(RoleNames.Admin)]
    public override Task<ActionResult<ServiceCategoryResponse>> Update(int id, [FromBody] ServiceCategoryUpdateRequest request)
    {
        return base.Update(id, request);
    }

    [Authorization(RoleNames.Admin)]
    public override Task<IActionResult> Delete(int id)
    {
        return base.Delete(id);
    }
}
