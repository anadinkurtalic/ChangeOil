using ChangeOil.WebAPI.Services.AccessManager;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ChangeOil.WebAPI.Filters
{
    /// <summary>
    /// Restricts access to an endpoint to users with one of the given roles, e.g. <c>[Authorization(RoleNames.Admin)]</c>.
    /// </summary>
    public class AuthorizationAttribute : TypeFilterAttribute
    {
        public AuthorizationAttribute(params string[] roles) : base(typeof(AuthorizationFilter))
        {
            Arguments = new object[] { roles };
        }

        public class AuthorizationFilter : IAuthorizationFilter
        {
            private readonly string[] _roles;

            public AuthorizationFilter(string[] roles)
            {
                _roles = roles;
            }

            public void OnAuthorization(AuthorizationFilterContext context)
            {
                var userRole = context.HttpContext.User.Claims
                    .FirstOrDefault(c => c.Type == ClaimNames.Role || c.Type == "role")?.Value;

                if (userRole == null || !_roles.Contains(userRole))
                {
                    context.Result = new ForbidResult();
                }
            }
        }
    }
}
