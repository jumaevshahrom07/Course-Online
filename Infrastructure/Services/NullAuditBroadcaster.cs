using Application.DTOs.AuditLogDto;
using Application.Interfaces;

namespace Infrastructure.Services;

// RazorApp calls AuditLogService in-process too but doesn't host the
// SignalR hub (only WebApi does) — this satisfies the DI dependency there
// without pulling in any real-time infrastructure it doesn't need.
public class NullAuditBroadcaster : IAuditBroadcaster
{
    public Task BroadcastNewEntryAsync(GetAuditLogEntryDto entry) => Task.CompletedTask;
}
