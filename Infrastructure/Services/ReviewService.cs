using Application.Common;
using Application.DTOs.ReviewDto;
using Application.Interfaces;
using Application.Repositories;
using Domain.Entities;
using Domain.Enums;

namespace Infrastructure.Services;

public class ReviewService(
    IReviewRepository reviewRepository,
    ICourseRepository courseRepository,
    IEnrollmentRepository enrollmentRepository,
    IAuditLogService auditLogService) : IReviewService
{
    private static bool IsStaff(string? role) => role is "Admin" or "SuperAdmin" or "Moderator";

    public async Task<Result<List<GetReviewDto>>> GetAllAsync(Guid courseId, string? viewerRole = null)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<List<GetReviewDto>>.Fail("Course not found", ErrorType.NotFound);
        }

        var query = await reviewRepository.GetAll();
        var filtered = query.Where(r => r.CourseId == courseId);

        // Hidden reviews stay in the DB (moderation, not deletion) but never
        // show up for regular students/public — only staff see everything.
        if (!IsStaff(viewerRole))
        {
            filtered = filtered.Where(r => r.Status != ReviewStatus.Hidden);
        }

        var reviews = filtered
            .Select(r => new GetReviewDto
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                CourseId = r.CourseId,
                CourseTitle = course.Title,
                StudentId = r.StudentId,
                StudentName = r.Student.FullName,
                Status = r.Status,
                ModerationNote = r.ModerationNote
            })
            .ToList();

        return Result<List<GetReviewDto>>.Ok(reviews);
    }

    public async Task<Result<GetReviewDto>> CreateAsync(Guid courseId, string studentId, CreateReviewDto dto)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<GetReviewDto>.Fail("Course not found", ErrorType.NotFound);
        }

        var enrollment = await enrollmentRepository.GetEnrollment(
            e => e.CourseId == courseId &&
            e.StudentId == studentId &&
             (e.Status == EnrollmentStatus.Active || e.Status == EnrollmentStatus.Completed));

        if (enrollment is null)
        {
            return Result<GetReviewDto>.Fail("You are not enrolled in this course", ErrorType.Forbidden);
        }

        var existing = await reviewRepository.GetReview(
            r => r.CourseId == courseId && r.StudentId == studentId);

        if (existing is not null)
        {
            return Result<GetReviewDto>.Fail("You already reviewed this course", ErrorType.Conflict);
        }

        var review = new Review
        {
            Rating = dto.Rating,
            Comment = dto.Comment,
            CourseId = courseId,
            StudentId = studentId
        };

        var result = await reviewRepository.CreateReview(review);
        if (result == 0)
        {
            return Result<GetReviewDto>.Fail("Failed to create review", ErrorType.Internal);
        }

        var created = await reviewRepository.GetReview(r => r.Id == review.Id);

        return Result<GetReviewDto>.Ok(new GetReviewDto
        {
            Id = created!.Id,
            Rating = created.Rating,
            Comment = created.Comment,
            CreatedAt = created.CreatedAt,
            CourseId = created.CourseId,
            StudentId = created.StudentId,
            StudentName = created.Student.FullName
        });
    }

    public async Task<Result<GetReviewDto>> UpdateAsync(Guid courseId, Guid id, string studentId, UpdateReviewDto dto)
    {
        var review = await reviewRepository.GetReview(
            r => r.Id == id && r.CourseId == courseId && r.StudentId == studentId);

        if (review is null)
        {
            return Result<GetReviewDto>.Fail("Review not found", ErrorType.NotFound);
        }

        review.Rating = dto.Rating;
        review.Comment = dto.Comment;

        var result = await reviewRepository.UpdateReview(review);
        if (result == 0)
        {
            return Result<GetReviewDto>.Fail("Failed to update review", ErrorType.Internal);
        }

        return Result<GetReviewDto>.Ok(new GetReviewDto
        {
            Id = review.Id,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt,
            CourseId = review.CourseId,
            StudentId = review.StudentId,
            StudentName = review.Student.FullName
        });
    }

    public async Task<Result<string>> DeleteAsync(Guid courseId, Guid id, string userId, string role)
    {
        var review = await reviewRepository.GetReview(r => r.Id == id && r.CourseId == courseId);
        if (review is null)
        {
            return Result<string>.Fail("Review not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && review.StudentId != userId)
        {
            return Result<string>.Fail("Access denied", ErrorType.Forbidden);
        }

        var result = await reviewRepository.DeleteReview(review);
        if (result == 0)
        {
            return Result<string>.Fail("Failed to delete review", ErrorType.Internal);
        }

        return Result<string>.Ok("Review deleted successfully");
    }

    public async Task<Result<GetReviewDto>> ModerateAsync(Guid reviewId, ModerateReviewDto dto, string moderatorId, string moderatorRole)
    {
        var review = await reviewRepository.GetReview(r => r.Id == reviewId);
        if (review is null)
        {
            return Result<GetReviewDto>.Fail("Review not found", ErrorType.NotFound);
        }

        var oldStatus = review.Status;
        review.Status = dto.Status;
        review.ModerationNote = dto.Note;

        var result = await reviewRepository.UpdateReview(review);
        if (result == 0)
        {
            return Result<GetReviewDto>.Fail("Failed to moderate review", ErrorType.Internal);
        }

        if (oldStatus != dto.Status)
        {
            await auditLogService.LogAsync(
                actorUserId: moderatorId,
                actorName: moderatorId,
                actorRole: moderatorRole,
                action: "ReviewModerated",
                entityType: "Review",
                entityId: review.Id.ToString(),
                description: $"{moderatorRole} moderated a review on '{review.Course.Title}': {oldStatus} -> {dto.Status}",
                oldValue: oldStatus.ToString(),
                newValue: dto.Status.ToString());
        }

        return Result<GetReviewDto>.Ok(new GetReviewDto
        {
            Id = review.Id,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt,
            CourseId = review.CourseId,
            CourseTitle = review.Course.Title,
            StudentId = review.StudentId,
            StudentName = review.Student.FullName,
            Status = review.Status,
            ModerationNote = review.ModerationNote
        });
    }

    public async Task<Result<List<GetReviewDto>>> GetModerationQueueAsync()
    {
        var query = await reviewRepository.GetAll();
        var flagged = query
            .Where(r => r.Status == ReviewStatus.Flagged)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new GetReviewDto
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                CourseId = r.CourseId,
                CourseTitle = r.Course.Title,
                StudentId = r.StudentId,
                StudentName = r.Student.FullName,
                Status = r.Status,
                ModerationNote = r.ModerationNote
            })
            .ToList();

        return Result<List<GetReviewDto>>.Ok(flagged);
    }
}