using Application.Common;
using Application.DTOs.FeatureFlagDto;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence.DataContext;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class FeatureFlagService(
    AppDbContext context,
    UserManager<User> userManager,
    IAuditLogService auditLogService) : IFeatureFlagService
{
    private static FeatureFlagDto ToDto(FeatureFlag f) => new()
    {
        Key = f.Key,
        IsEnabled = f.IsEnabled,
        Description = f.Description,
        UpdatedAt = f.UpdatedAt
    };

    public async Task<Result<List<FeatureFlagDto>>> GetAllAsync()
    {
        var flags = await context.FeatureFlags.OrderBy(f => f.Key).ToListAsync();
        return Result<List<FeatureFlagDto>>.Ok(flags.Select(ToDto).ToList());
    }

    public async Task<bool> IsEnabledAsync(string key)
    {
        var flag = await context.FeatureFlags.FirstOrDefaultAsync(f => f.Key == key);
        return flag?.IsEnabled ?? false;
    }

    public async Task<Result<FeatureFlagDto>> SetAsync(string key, bool isEnabled, string? description, string actingUserId, string actingUserRole)
    {
        var flag = await context.FeatureFlags.FirstOrDefaultAsync(f => f.Key == key);
        var wasEnabled = flag?.IsEnabled ?? false;

        if (flag is null)
        {
            flag = new FeatureFlag { Key = key, IsEnabled = isEnabled, Description = description };
            await context.FeatureFlags.AddAsync(flag);
        }
        else
        {
            flag.IsEnabled = isEnabled;
            if (description is not null)
            {
                flag.Description = description;
            }
            flag.UpdatedAt = DateTime.UtcNow;
        }

        await context.SaveChangesAsync();

        if (wasEnabled != isEnabled)
        {
            var actor = await userManager.FindByIdAsync(actingUserId);
            await auditLogService.LogAsync(
                actorUserId: actingUserId,
                actorName: actor?.FullName ?? actingUserRole,
                actorRole: actingUserRole,
                action: "FeatureFlagChanged",
                entityType: "FeatureFlag",
                entityId: key,
                description: $"{actingUserRole} {actor?.FullName ?? actingUserId} set feature flag '{key}': {wasEnabled} -> {isEnabled}",
                oldValue: wasEnabled.ToString(),
                newValue: isEnabled.ToString());
        }

        return Result<FeatureFlagDto>.Ok(ToDto(flag));
    }
}
