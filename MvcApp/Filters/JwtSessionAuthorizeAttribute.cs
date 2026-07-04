using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MvcApp.Filters;

/// <summary>
/// Replaces ASP.NET Core Identity's cookie-based [Authorize]. Checks that:
/// 1) A JWT token exists in Session (the user logged in through the backend API), and
/// 2) The logged-in user's role is in <see cref="Roles"/> (defaults to "SuperAdmin"/"Admin", since
///    most controllers in this project remain admin-tier-only). Pass specific roles for the
///    Instructor/Student self-service areas, e.g. [JwtSessionAuthorize(Roles = new[] { "Instructor" })].
/// </summary>
public class JwtSessionAuthorizeAttribute : ActionFilterAttribute
{
    public string[] Roles { get; set; } = { "SuperAdmin", "Admin" };

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var session = context.HttpContext.Session;
        var token = session.GetString("Token");

        if (string.IsNullOrEmpty(token))
        {
            context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl = context.HttpContext.Request.Path.Value });
            return;
        }

        var role = session.GetString("Role");
        if (role is null || !Roles.Contains(role))
        {
            context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
            return;
        }

        base.OnActionExecuting(context);
    }
}
