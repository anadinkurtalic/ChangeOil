using ChangeOil.Model.Access;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>
/// Countries can be read by every signed-in user (e.g. for dropdowns); only an administrator can change them.
/// </summary>
[ApiController]
[Route("[controller]")]
public class CountriesController
    : BaseCRUDController<CountryResponse, CountrySearch, CountryInsertRequest, CountryUpdateRequest, ICountryService>
{
    public CountriesController(ICountryService service) : base(service)
    {
    }

    [Authorization(RoleNames.Admin)]
    public override Task<ActionResult<CountryResponse>> Create([FromBody] CountryInsertRequest request)
    {
        return base.Create(request);
    }

    [Authorization(RoleNames.Admin)]
    public override Task<ActionResult<CountryResponse>> Update(int id, [FromBody] CountryUpdateRequest request)
    {
        return base.Update(id, request);
    }

    [Authorization(RoleNames.Admin)]
    public override Task<IActionResult> Delete(int id)
    {
        return base.Delete(id);
    }
}
