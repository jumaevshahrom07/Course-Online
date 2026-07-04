using Application.Common;
using Application.DTOs.ReviewDto;

namespace Application.Interfaces;

public interface IReviewService
{

    Task<Result<List<GetReviewDto>>> GetAllAsync(Guid courseId, string? viewerRole = null);
    Task<Result<GetReviewDto>> CreateAsync(Guid courseId, string studentId, CreateReviewDto dto);
    Task<Result<GetReviewDto>> UpdateAsync(Guid courseId, Guid id, string studentId, UpdateReviewDto dto);
    Task<Result<string>> DeleteAsync(Guid courseId, Guid id, string userId, string role);

    // Design spec 2.3 — Moderator/Admin/SuperAdmin only.
    Task<Result<GetReviewDto>> ModerateAsync(Guid reviewId, ModerateReviewDto dto, string moderatorId, string moderatorRole);

    // Cross-course queue — every Flagged review across the whole platform,
    // newest first. This is what turns the Blazor "Moderation Queue" from a
    // placeholder into a real page.
    Task<Result<List<GetReviewDto>>> GetModerationQueueAsync();
}