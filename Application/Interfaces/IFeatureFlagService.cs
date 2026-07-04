using Application.Common;
using Application.DTOs.FeatureFlagDto;

namespace Application.Interfaces;

public interface IFeatureFlagService
{
    Task<Result<List<FeatureFlagDto>>> GetAllAsync();

    // Cheap boolean check for middleware/other services — doesn't need the
    // full Result<T> wrapper, a missing flag just reads as "off".
    Task<bool> IsEnabledAsync(string key);

    Task<Result<FeatureFlagDto>> SetAsync(string key, bool isEnabled, string? description, string actingUserId, string actingUserRole);
}
