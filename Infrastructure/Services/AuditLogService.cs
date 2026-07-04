using Application.Common;
using Application.DTOs.AuditLogDto;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class AuditLogService(
    AppDbContext context,
    IAuditBroadcaster auditBroadcaster,
    ILogger<AuditLogService> logger) : IAuditLogService
{
    public async Task LogAsync(string actorUserId, string actorName, string actorRole, string action,
        string? entityType, string? entityId, string description, string? oldValue = null, string? newValue = null)
    {
        try
        {
            var entry = new AuditLogEntry
            {
                ActorUserId = actorUserId,
                ActorName = actorName,
                ActorRole = actorRole,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                Description = description,
                OldValue = oldValue,
                NewValue = newValue
            };
            await context.AuditLogEntries.AddAsync(entry);
            await context.SaveChangesAsync();

            await auditBroadcaster.BroadcastNewEntryAsync(new GetAuditLogEntryDto
            {
                Id = entry.Id,
                Timestamp = entry.Timestamp,
                ActorUserId = entry.ActorUserId,
                ActorName = entry.ActorName,
                ActorRole = entry.ActorRole,
                Action = entry.Action,
                EntityType = entry.EntityType,
                EntityId = entry.EntityId,
                Description = entry.Description
            });
        }
        catch (Exception e)
        {
            // Audit logging (and its live broadcast) must never be the reason
            // the actual action fails — log the failure and move on.
            logger.LogError(e, "Failed to write/broadcast audit log entry for action {Action}", action);
        }
    }

    public async Task<Result<List<GetAuditLogEntryDto>>> GetRecentAsync(int count, string requesterUserId, string requesterRole)
    {
        if (requesterRole != "SuperAdmin" && requesterRole != "Admin")
        {
            return Result<List<GetAuditLogEntryDto>>.Fail("Access denied", ErrorType.Forbidden);
        }

        var clampedCount = Math.Clamp(count, 1, 500);

        var query = context.AuditLogEntries.AsQueryable();
        if (requesterRole == "Admin")
        {
            query = query.Where(a => a.ActorUserId == requesterUserId);
        }

        var entries = await query
            .OrderByDescending(a => a.Timestamp)
            .Take(clampedCount)
            .Select(a => new GetAuditLogEntryDto
            {
                Id = a.Id,
                Timestamp = a.Timestamp,
                ActorUserId = a.ActorUserId,
                ActorName = a.ActorName,
                ActorRole = a.ActorRole,
                Action = a.Action,
                EntityType = a.EntityType,
                EntityId = a.EntityId,
                Description = a.Description
            })
            .ToListAsync();

        return Result<List<GetAuditLogEntryDto>>.Ok(entries);
    }
}
