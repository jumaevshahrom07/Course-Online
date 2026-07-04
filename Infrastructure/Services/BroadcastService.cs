using Application.Common;
using Application.DTOs.BroadcastDto;
using Application.Interfaces;
using Application.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence.DataContext;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class BroadcastService(
    AppDbContext context,
    ICourseRepository courseRepository,
    IEnrollmentRepository enrollmentRepository,
    UserManager<User> userManager,
    IAuditLogService auditLogService) : IBroadcastService
{
    private static bool IsAdminTier(string role) => role is "Admin" or "SuperAdmin";

    public async Task<Result<GetBroadcastDto>> SendAsync(CreateBroadcastDto dto, string senderId, string senderRole)
    {
        if (dto.Audience == BroadcastAudience.CourseStudents)
        {
            if (dto.CourseId is null)
            {
                return Result<GetBroadcastDto>.Fail("CourseId is required for CourseStudents audience", ErrorType.Validation);
            }

            var course = await courseRepository.GetCourse(c => c.Id == dto.CourseId);
            if (course is null)
            {
                return Result<GetBroadcastDto>.Fail("Course not found", ErrorType.NotFound);
            }

            if (!IsAdminTier(senderRole) && course.InstructorId != senderId)
            {
                return Result<GetBroadcastDto>.Fail("Access denied", ErrorType.Forbidden);
            }
        }
        else if (!IsAdminTier(senderRole))
        {
            // Instructor can only ever target their own course's students —
            // broadcasting to "everyone" or "all students" platform-wide is
            // an Admin-tier action.
            return Result<GetBroadcastDto>.Fail("Instructors can only broadcast to their own course", ErrorType.Forbidden);
        }

        var sender = await userManager.FindByIdAsync(senderId);
        var broadcast = new Broadcast
        {
            Title = dto.Title,
            Message = dto.Message,
            SenderId = senderId,
            SenderRole = senderRole,
            Audience = dto.Audience,
            CourseId = dto.Audience == BroadcastAudience.CourseStudents ? dto.CourseId : null
        };

        await context.Broadcasts.AddAsync(broadcast);
        await context.SaveChangesAsync();

        await auditLogService.LogAsync(
            actorUserId: senderId,
            actorName: sender?.FullName ?? senderRole,
            actorRole: senderRole,
            action: "BroadcastSent",
            entityType: "Broadcast",
            entityId: broadcast.Id.ToString(),
            description: $"{senderRole} {sender?.FullName ?? senderId} sent a broadcast ({dto.Audience}): \"{dto.Title}\"");

        return Result<GetBroadcastDto>.Ok(new GetBroadcastDto
        {
            Id = broadcast.Id,
            Title = broadcast.Title,
            Message = broadcast.Message,
            SenderName = sender?.FullName ?? senderRole,
            SenderRole = senderRole,
            Audience = broadcast.Audience,
            CreatedAt = broadcast.CreatedAt
        });
    }

    public async Task<Result<List<GetBroadcastDto>>> GetMyFeedAsync(string userId, string role, int count = 20)
    {
        var clampedCount = Math.Clamp(count, 1, 100);

        var myCourseIds = new List<Guid>();
        if (role == "Student")
        {
            var enrollmentQuery = await enrollmentRepository.GetAll();
            myCourseIds = enrollmentQuery
                .Where(e => e.StudentId == userId && e.Status == EnrollmentStatus.Active)
                .Select(e => e.CourseId)
                .ToList();
        }
        else if (role == "Instructor")
        {
            var courseQuery = await courseRepository.GetAll();
            myCourseIds = courseQuery.Where(c => c.InstructorId == userId).Select(c => c.Id).ToList();
        }

        var query = context.Broadcasts.Include(b => b.Sender).Include(b => b.Course).AsQueryable();

        query = role switch
        {
            "Student" => query.Where(b =>
                b.Audience == BroadcastAudience.AllUsers ||
                b.Audience == BroadcastAudience.AllStudents ||
                (b.Audience == BroadcastAudience.CourseStudents && b.CourseId != null && myCourseIds.Contains(b.CourseId.Value))),
            "Instructor" => query.Where(b =>
                b.Audience == BroadcastAudience.AllUsers ||
                b.Audience == BroadcastAudience.AllInstructors ||
                (b.Audience == BroadcastAudience.CourseStudents && b.CourseId != null && myCourseIds.Contains(b.CourseId.Value))),
            // Admin-tier sees everything, for oversight.
            _ => query
        };

        var broadcasts = await query
            .OrderByDescending(b => b.CreatedAt)
            .Take(clampedCount)
            .Select(b => new GetBroadcastDto
            {
                Id = b.Id,
                Title = b.Title,
                Message = b.Message,
                SenderName = b.Sender.FullName,
                SenderRole = b.SenderRole,
                Audience = b.Audience,
                CourseTitle = b.Course != null ? b.Course.Title : null,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync();

        return Result<List<GetBroadcastDto>>.Ok(broadcasts);
    }
}
