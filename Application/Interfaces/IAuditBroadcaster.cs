using Application.DTOs.AuditLogDto;

namespace Application.Interfaces;

// Lets AuditLogService (Infrastructure) push a live update somewhere without
// knowing HOW — SignalR lives in WebApi (a Web SDK project with access to
// ASP.NET Core's real-time stack), which Infrastructure (a plain class
// library) can't reference without creating a circular project dependency.
public interface IAuditBroadcaster
{
    Task BroadcastNewEntryAsync(GetAuditLogEntryDto entry);
}
