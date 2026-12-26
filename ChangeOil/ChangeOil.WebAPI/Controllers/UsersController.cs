using ChangeOil.Model.Access;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using ChangeOil.Services.Resources;
using ChangeOil.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : BaseCRUDController<UserResponse, UserSearch, UserInsertRequest, UserUpdateRequest, IUserService>
{
    private readonly IAuthenticatedUserAccessor _currentUser;

    public UsersController(IUserService userService, IAuthenticatedUserAccessor currentUser) : base(userService)
    {
        _currentUser = currentUser;
    }

    [Authorization(RoleNames.Admin)]
    public override Task<PageResult<UserResponse>> GetAll([FromQuery] UserSearch? search)
    {
        return base.GetAll(search);
    }

    // An administrator can see and change all users; everyone else can only access their own profile.
    public override async Task<ActionResult<UserResponse>> GetById(int id)
    {
        if (!IsAdminOrOwner(id))
        {
            return Forbid();
        }

        return await base.GetById(id);
    }

    [Authorization(RoleNames.Admin)]
    public override Task<ActionResult<UserResponse>> Create([FromBody] UserInsertRequest request)
    {
        return base.Create(request);
    }

    public override async Task<ActionResult<UserResponse>> Update(int id, [FromBody] UserUpdateRequest request)
    {
        if (!IsAdminOrOwner(id))
        {
            return Forbid();
        }

        return await base.Update(id, request);
    }

    [Authorization(RoleNames.Admin)]
    public override Task<IActionResult> Delete(int id)
    {
        return base.Delete(id);
    }

    /// <summary>
    /// A user changes their own password by confirming the old one.
    /// </summary>
    [HttpPut("ChangePassword")]
    public async Task<IActionResult> ChangePassword([FromBody] UserPasswordChangeRequest request)
    {
        if (_currentUser.GetUserId() != request.Id)
        {
            return Forbid();
        }

        await _service.ChangePasswordAsync(request);
        return Ok(new { message = Messages.PasswordChanged });
    }

    private bool IsAdminOrOwner(int userId)
    {
        return _currentUser.IsInRole(RoleNames.Admin) || _currentUser.GetUserId() == userId;
    }
}
