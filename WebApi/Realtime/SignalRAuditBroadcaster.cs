using Application.DTOs.AuditLogDto;
using Application.Interfaces;
using Microsoft.AspNetCore.SignalR;
using WebApi.Hubs;

namespace WebApi.Realtime;

public class SignalRAuditBroadcaster(IHubContext<AuditLogHub> hubContext) : IAuditBroadcaster
{
    public async Task BroadcastNewEntryAsync(GetAuditLogEntryDto entry)
    {
        // Push to every connected Owner Console client — a plain DTO, not
        // the entity itself, keeps the wire payload small and avoids ever
        // leaking EF tracking/navigation baggage over the wire.
        await hubContext.Clients.All.SendAsync("NewAuditEntry", entry);
    }
}
