using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HotelHub.Infrastructure;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class SessionAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    private readonly string[] _roles;

    public SessionAuthorizeAttribute(params string[] roles)
    {
        _roles = roles ?? Array.Empty<string>();
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var session = context.HttpContext.Session;
        var username = session.GetString("Username");

        if (string.IsNullOrWhiteSpace(username))
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
            return;
        }

        if (_roles.Length == 0)
            return;

        var currentRole = session.GetString("Role") ?? string.Empty;
        var allowed = _roles.Any(role =>
            string.Equals(role, currentRole, StringComparison.OrdinalIgnoreCase));

        if (!allowed)
        {
            context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
        }
    }
}
