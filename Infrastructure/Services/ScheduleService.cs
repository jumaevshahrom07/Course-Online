using Application.Common;
using Application.DTOs.ScheduleDto;
using Application.Interfaces;
using Application.Repositories;
using Domain.Entities;
using Domain.Enums;

namespace Infrastructure.Services;

public class ScheduleService(
    IScheduleRepository scheduleRepository,
    ICourseRepository courseRepository,
    IEnrollmentRepository enrollmentRepository) : IScheduleService
{
    private static bool IsAdminTier(string role) => role is "Admin" or "SuperAdmin";

    private static GetScheduleSlotDto ToDto(ScheduleSlot s) => new()
    {
        Id = s.Id,
        CourseId = s.CourseId,
        CourseTitle = s.Course?.Title ?? string.Empty,
        InstructorId = s.Course?.InstructorId ?? string.Empty,
        InstructorName = s.Course?.Instructor?.FullName ?? string.Empty,
        DayOfWeek = s.DayOfWeek,
        StartTime = s.StartTime,
        EndTime = s.EndTime,
        Location = s.Location,
        EffectiveFrom = s.EffectiveFrom,
        EffectiveTo = s.EffectiveTo
    };

    public async Task<Result<GetScheduleSlotDto>> CreateAsync(Guid courseId, string instructorId, string role, UpsertScheduleSlotDto dto)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<GetScheduleSlotDto>.Fail("Course not found", ErrorType.NotFound);
        }

        if (!IsAdminTier(role) && course.InstructorId != instructorId)
        {
            return Result<GetScheduleSlotDto>.Fail("Access denied", ErrorType.Forbidden);
        }

        if (dto.StartTime >= dto.EndTime)
        {
            return Result<GetScheduleSlotDto>.Fail("Start time must be before end time", ErrorType.Validation);
        }

        var overlap = await HasOverlapAsync(courseId, dto.DayOfWeek, dto.StartTime, dto.EndTime, excludeSlotId: null);
        if (overlap)
        {
            return Result<GetScheduleSlotDto>.Fail("This course already has an overlapping slot on that day", ErrorType.Conflict);
        }

        var slot = new ScheduleSlot
        {
            CourseId = courseId,
            DayOfWeek = dto.DayOfWeek,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Location = dto.Location,
            EffectiveFrom = dto.EffectiveFrom,
            EffectiveTo = dto.EffectiveTo
        };

        var created = await scheduleRepository.Add(slot);
        created.Course = course;
        return Result<GetScheduleSlotDto>.Ok(ToDto(created));
    }

    public async Task<Result<GetScheduleSlotDto>> UpdateAsync(Guid slotId, string instructorId, string role, UpsertScheduleSlotDto dto)
    {
        var slot = await scheduleRepository.GetSlot(s => s.Id == slotId);
        if (slot is null)
        {
            return Result<GetScheduleSlotDto>.Fail("Schedule slot not found", ErrorType.NotFound);
        }

        if (!IsAdminTier(role) && slot.Course.InstructorId != instructorId)
        {
            return Result<GetScheduleSlotDto>.Fail("Access denied", ErrorType.Forbidden);
        }

        if (dto.StartTime >= dto.EndTime)
        {
            return Result<GetScheduleSlotDto>.Fail("Start time must be before end time", ErrorType.Validation);
        }

        var overlap = await HasOverlapAsync(slot.CourseId, dto.DayOfWeek, dto.StartTime, dto.EndTime, excludeSlotId: slotId);
        if (overlap)
        {
            return Result<GetScheduleSlotDto>.Fail("This course already has an overlapping slot on that day", ErrorType.Conflict);
        }

        slot.DayOfWeek = dto.DayOfWeek;
        slot.StartTime = dto.StartTime;
        slot.EndTime = dto.EndTime;
        slot.Location = dto.Location;
        slot.EffectiveFrom = dto.EffectiveFrom;
        slot.EffectiveTo = dto.EffectiveTo;

        await scheduleRepository.Update(slot);
        return Result<GetScheduleSlotDto>.Ok(ToDto(slot));
    }

    public async Task<Result<bool>> DeleteAsync(Guid slotId, string instructorId, string role)
    {
        var slot = await scheduleRepository.GetSlot(s => s.Id == slotId);
        if (slot is null)
        {
            return Result<bool>.Fail("Schedule slot not found", ErrorType.NotFound);
        }

        if (!IsAdminTier(role) && slot.Course.InstructorId != instructorId)
        {
            return Result<bool>.Fail("Access denied", ErrorType.Forbidden);
        }

        await scheduleRepository.Delete(slot);
        return Result<bool>.Ok(true);
    }

    public async Task<Result<List<GetScheduleSlotDto>>> GetByCourseAsync(Guid courseId, string userId, string role)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<List<GetScheduleSlotDto>>.Fail("Course not found", ErrorType.NotFound);
        }

        if (role == "Student")
        {
            var enrollment = await enrollmentRepository.GetEnrollment(
                e => e.CourseId == courseId && e.StudentId == userId && e.Status == EnrollmentStatus.Active);
            if (enrollment is null)
            {
                return Result<List<GetScheduleSlotDto>>.Fail("You are not enrolled in this course", ErrorType.Forbidden);
            }
        }
        else if (!IsAdminTier(role) && course.InstructorId != userId)
        {
            return Result<List<GetScheduleSlotDto>>.Fail("Access denied", ErrorType.Forbidden);
        }

        var slots = await scheduleRepository.GetByCourse(courseId);
        foreach (var slot in slots) slot.Course = course;

        return Result<List<GetScheduleSlotDto>>.Ok(slots.Select(ToDto).ToList());
    }

    public async Task<Result<List<GetScheduleSlotDto>>> GetWeeklyGridAsync(string userId, string role)
    {
        var courseIds = await GetScopedCourseIdsAsync(userId, role);
        var slots = await scheduleRepository.GetByCourseIds(courseIds);
        return Result<List<GetScheduleSlotDto>>.Ok(slots.Select(ToDto).ToList());
    }

    public async Task<Result<NextSessionDto?>> GetNextSessionAsync(string userId, string role)
    {
        var courseIds = await GetScopedCourseIdsAsync(userId, role);
        var slots = await scheduleRepository.GetByCourseIds(courseIds);
        if (slots.Count == 0)
        {
            return Result<NextSessionDto?>.Ok(null);
        }

        var now = DateTime.UtcNow;
        NextSessionDto? best = null;

        foreach (var slot in slots)
        {
            var occurrence = NextOccurrence(slot, now);
            if (occurrence is null) continue;

            if (best is null || occurrence.Value < best.NextOccurrenceStart)
            {
                var duration = slot.EndTime - slot.StartTime;
                best = new NextSessionDto
                {
                    ScheduleSlotId = slot.Id,
                    CourseId = slot.CourseId,
                    CourseTitle = slot.Course?.Title ?? string.Empty,
                    NextOccurrenceStart = occurrence.Value,
                    NextOccurrenceEnd = occurrence.Value + duration,
                    Location = slot.Location,
                    IsToday = occurrence.Value.Date == now.Date
                };
            }
        }

        return Result<NextSessionDto?>.Ok(best);
    }

    // Resolves a weekly-recurring slot to its next concrete DateTime, honoring
    // EffectiveFrom/EffectiveTo term boundaries. Returns null if the slot's
    // term has already ended.
    private static DateTime? NextOccurrence(ScheduleSlot slot, DateTime nowUtc)
    {
        var today = DateOnly.FromDateTime(nowUtc);
        if (slot.EffectiveTo is not null && today > slot.EffectiveTo)
        {
            return null;
        }

        for (var i = 0; i < 8; i++)
        {
            var candidateDate = today.AddDays(i);
            if (candidateDate.DayOfWeek != slot.DayOfWeek) continue;
            if (slot.EffectiveFrom is not null && candidateDate < slot.EffectiveFrom) continue;
            if (slot.EffectiveTo is not null && candidateDate > slot.EffectiveTo) continue;

            var candidateStart = candidateDate.ToDateTime(slot.StartTime, DateTimeKind.Utc);
            if (candidateStart >= nowUtc)
            {
                return candidateStart;
            }
        }

        return null;
    }

    private async Task<bool> HasOverlapAsync(Guid courseId, DayOfWeek day, TimeOnly start, TimeOnly end, Guid? excludeSlotId)
    {
        var existing = await scheduleRepository.GetByCourse(courseId);
        return existing.Any(s =>
            s.Id != excludeSlotId &&
            s.DayOfWeek == day &&
            s.StartTime < end &&
            start < s.EndTime);
    }

    private async Task<List<Guid>> GetScopedCourseIdsAsync(string userId, string role)
    {
        if (role == "Student")
        {
            var enrollmentQuery = await enrollmentRepository.GetAll();
            return enrollmentQuery
                .Where(e => e.StudentId == userId && e.Status == EnrollmentStatus.Active)
                .Select(e => e.CourseId)
                .Distinct()
                .ToList();
        }

        var courseQuery = await courseRepository.GetAll();
        return IsAdminTier(role)
            ? courseQuery.Select(c => c.Id).ToList()
            : courseQuery.Where(c => c.InstructorId == userId).Select(c => c.Id).ToList();
    }
}
