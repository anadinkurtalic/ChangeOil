using ChangeOil.Model.Access;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>
/// Clients write and read reviews (mobile app); workshop employees read the reviews of their workshop (desktop app).
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorization(RoleNames.Client, RoleNames.Workshop)]
public class ReviewsController
    : BaseCRUDController<ReviewResponse, ReviewSearch, ReviewInsertRequest, ReviewUpdateRequest, IReviewService>
{
    public ReviewsController(IReviewService service) : base(service)
    {
    }

    [Authorization(RoleNames.Client)]
    public override Task<ActionResult<ReviewResponse>> Create([FromBody] ReviewInsertRequest request)
    {
        return base.Create(request);
    }

    [Authorization(RoleNames.Client)]
    public override Task<ActionResult<ReviewResponse>> Update(int id, [FromBody] ReviewUpdateRequest request)
    {
        return base.Update(id, request);
    }

    [Authorization(RoleNames.Client)]
    public override Task<IActionResult> Delete(int id)
    {
        return base.Delete(id);
    }
}
