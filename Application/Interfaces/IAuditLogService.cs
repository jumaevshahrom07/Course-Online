using Application.Common;
using Application.DTOs.AuditLogDto;

namespace Application.Interfaces;

public interface IAuditLogService
{
    // Fire-and-forget style write, called explicitly from the service method
    // performing the sensitive action (role changes, deletions, settings).
    Task LogAsync(string actorUserId, string actorName, string actorRole, string action,
        string? entityType, string? entityId, string description, string? oldValue = null, string? newValue = null);

    // SuperAdmin sees the full log. Admin is restricted to entries they
    // themselves authored — the access matrix also says "actions over their
    // own objects", but this system's Admin tier doesn't really "own"
    // individual entities the way Instructor owns courses, so that half is
    // simplified to just their own actions for now rather than guessing at
    // an ownership rule that doesn't clearly apply.
    Task<Result<List<GetAuditLogEntryDto>>> GetRecentAsync(int count, string requesterUserId, string requesterRole);
}
