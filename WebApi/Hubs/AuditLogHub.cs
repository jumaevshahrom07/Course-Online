using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace WebApi.Hubs;

// Design spec 3.1 — live "Recent critical actions" feed on Owner Console.
// SuperAdmin/Admin-only: connecting clients get pushed new audit entries
// as they happen, instead of the Blazor page polling every 5 seconds.
[Authorize(Policy = "ViewAuditLog")]
public class AuditLogHub : Hub
{
    // No custom methods needed — clients only ever receive
    // ("NewAuditEntry", entry), broadcast from AuditLogService.LogAsync.
    // Kept as a marker/connection-point class.
}
