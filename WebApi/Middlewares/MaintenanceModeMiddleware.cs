using System.Security.Claims;
using System.Text.Json;
using Application.Interfaces;

namespace WebApi.Middlewares;

// Design spec 2.1: SuperAdmin flips "maintenance-mode" on, everyone else gets
// a 503 with a clear JSON body instead of the API pretending to work. Checked
// early in the pipeline (registered right after routing) so it applies before
// any real controller logic runs, but after auth so we can tell SuperAdmin apart.
public class MaintenanceModeMiddleware
{
    private const string MaintenanceFlagKey = "maintenance-mode";

    private readonly RequestDelegate _next;

    public MaintenanceModeMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IFeatureFlagService featureFlagService)
    {
        // Never block the login endpoint or Swagger/Hangfire — a SuperAdmin
        // stuck in maintenance mode with no way to log back in defeats the
        // point of having an escape hatch at all.
        var path = context.Request.Path.Value ?? string.Empty;
        var isExempt = path.StartsWith("/api/auth/login", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/hangfire", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/api/feature-flags", StringComparison.OrdinalIgnoreCase);

        if (isExempt)
        {
            await _next(context);
            return;
        }

        var isMaintenanceOn = await featureFlagService.IsEnabledAsync(MaintenanceFlagKey);
        if (!isMaintenanceOn)
        {
            await _next(context);
            return;
        }

        var role = context.User.FindFirst(ClaimTypes.Role)?.Value;
        if (role == "SuperAdmin")
        {
            await _next(context);
            return;
        }

        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(new
        {
            message = "Платформа временно на техническом обслуживании. Попробуйте позже."
        }));
    }
}
