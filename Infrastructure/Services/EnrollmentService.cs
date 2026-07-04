using Application.Common;
using Application.DTOs.EnrollmentDto;
using Application.Interfaces;
using Application.Repositories;
using Domain.Entities;
using Domain.Enums;

namespace Infrastructure.Services;

public class EnrollmentService(
    IEnrollmentRepository enrollmentRepository,
    ICourseRepository courseRepository) : IEnrollmentService
{
    public async Task<Result<GetEnrollmentDto>> EnrollAsync(string studentId, CreateEnrollmentDto dto)
    {
        var course = await courseRepository.GetCourse(c => c.Id == dto.CourseId);
        if (course is null)
        {
            return Result<GetEnrollmentDto>.Fail("Course not found", ErrorType.NotFound);
        }

        if (course.Status != CourseStatus.Published)
        {
            return Result<GetEnrollmentDto>.Fail("Course is not published", ErrorType.Validation);
        }

        var existing = await enrollmentRepository.GetEnrollment(
            e => e.CourseId == dto.CourseId && e.StudentId == studentId);

        if (existing is not null)
        {
            return Result<GetEnrollmentDto>.Fail("Already enrolled in this course", ErrorType.Conflict);
        }

        var enrollment = new Enrollment
        {
            CourseId = dto.CourseId,
            StudentId = studentId,
            Status = EnrollmentStatus.Active
        };

        var result = await enrollmentRepository.CreateEnrollment(enrollment);
        if (result == 0)
        {
            return Result<GetEnrollmentDto>.Fail("Failed to enroll", ErrorType.Internal);
        }

        var created = await enrollmentRepository.GetEnrollment(e => e.Id == enrollment.Id);

        return Result<GetEnrollmentDto>.Ok(new GetEnrollmentDto
        {
            Id = created!.Id,
            EnrolledAt = created.EnrolledAt,
            CompletedAt = created.CompletedAt,
            Status = created.Status,
            ProgressPercent = created.ProgressPercent,
            CourseId = created.CourseId,
            CourseTitle = created.Course.Title,
            StudentId = created.StudentId,
            StudentName = created.Student.FullName
        });
    }

    public async Task<Result<string>> CancelAsync(Guid id, string studentId, string role)
    {
        var enrollment = role == "Admin" || role == "SuperAdmin"
            ? await enrollmentRepository.GetEnrollment(e => e.Id == id)
            : await enrollmentRepository.GetEnrollment(e => e.Id == id && e.StudentId == studentId);

        if (enrollment is null)
        {
            return Result<string>.Fail("Enrollment not found", ErrorType.NotFound);
        }

        var result = await enrollmentRepository.DeleteEnrollment(enrollment);
        if (result == 0)
        {
            return Result<string>.Fail("Failed to cancel enrollment", ErrorType.Internal);
        }

        return Result<string>.Ok("Enrollment cancelled successfully");
    }

    public async Task<Result<string>> UpdateStatusAsync(Guid id, string role, UpdateEnrollmentStatusDto dto)
    {
        if (role != "Admin" && role != "SuperAdmin")
        {
            return Result<string>.Fail("Access denied", ErrorType.Forbidden);
        }

        var enrollment = await enrollmentRepository.GetEnrollment(e => e.Id == id);
        if (enrollment is null)
        {
            return Result<string>.Fail("Enrollment not found", ErrorType.NotFound);
        }

        enrollment.Status = dto.Status;

        if (dto.Status == EnrollmentStatus.Completed)
        {
            enrollment.ProgressPercent = 100;
            enrollment.CompletedAt = DateTime.UtcNow;
        }
        else if (dto.Status == EnrollmentStatus.Active)
        {
            enrollment.CompletedAt = null;
        }

        var result = await enrollmentRepository.UpdateEnrollment(enrollment);
        if (result == 0)
        {
            return Result<string>.Fail("Failed to update enrollment status", ErrorType.Internal);
        }

        return Result<string>.Ok("Enrollment status updated successfully");
    }

    public async Task<Result<string>> UpdateProgressAsync(Guid id, string studentId, UpdateProgressDto dto)
    {
        var enrollment = await enrollmentRepository.GetEnrollment(
            e => e.Id == id && e.StudentId == studentId);

        if (enrollment is null)
        {
            return Result<string>.Fail("Enrollment not found", ErrorType.NotFound);
        }

        enrollment.ProgressPercent = dto.ProgressPercent;

        if (dto.ProgressPercent == 100)
        {
            enrollment.Status = Domain.Enums.EnrollmentStatus.Completed;
            enrollment.CompletedAt = DateTime.UtcNow;
        }

        var result = await enrollmentRepository.UpdateEnrollment(enrollment);
        if (result == 0)
        {
            return Result<string>.Fail("Failed to update progress", ErrorType.Internal);
        }

        return Result<string>.Ok("Progress updated successfully");
    }

    public async Task<Result<List<GetEnrollmentDto>>> GetMyEnrollmentsAsync(string studentId)
    {
        var query = await enrollmentRepository.GetAll();
        var enrollments = query
            .Where(e => e.StudentId == studentId)
            .Select(e => new GetEnrollmentDto
            {
                Id = e.Id,
                EnrolledAt = e.EnrolledAt,
                CompletedAt = e.CompletedAt,
                Status = e.Status,
                ProgressPercent = e.ProgressPercent,
                CourseId = e.CourseId,
                CourseTitle = e.Course.Title,
                StudentId = e.StudentId,
                StudentName = e.Student.FullName
            })
            .ToList();

        return Result<List<GetEnrollmentDto>>.Ok(enrollments);
    }

    public async Task<Result<PagedResult<GetEnrollmentDto>>> GetAllAsync(EnrollmentFilterDto filter)
    {
        var query = await enrollmentRepository.GetAll();

        if (filter.Status.HasValue)
        {
            query = query.Where(e => e.Status == filter.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.ToLower();
            query = query.Where(e =>
                e.Student.FullName.ToLower().Contains(search) ||
                e.Course.Title.ToLower().Contains(search));
        }

        var totalRecords = query.Count();
        var page = filter.Page < 1 ? 1 : filter.Page;
        var size = Math.Clamp(filter.PageSize, 1, 50);

        var enrollments = query
            .Skip((page - 1) * size)
            .Take(size)
            .Select(e => new GetEnrollmentDto
            {
                Id = e.Id,
                EnrolledAt = e.EnrolledAt,
                CompletedAt = e.CompletedAt,
                Status = e.Status,
                ProgressPercent = e.ProgressPercent,
                CourseId = e.CourseId,
                CourseTitle = e.Course.Title,
                StudentId = e.StudentId,
                StudentName = e.Student.FullName,
                InstructorNote = e.InstructorNote
            })
            .ToList();

        return Result<PagedResult<GetEnrollmentDto>>.Ok(
            PagedResult<GetEnrollmentDto>.Ok(enrollments, totalRecords, page, size)
        );
    }

    public async Task<Result<string>> UpdateInstructorNoteAsync(
        Guid enrollmentId, string userId, string role, UpdateInstructorNoteDto dto)
    {
        var enrollment = await enrollmentRepository.GetEnrollment(e => e.Id == enrollmentId);
        if (enrollment is null)
        {
            return Result<string>.Fail("Enrollment not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && enrollment.Course.InstructorId != userId)
        {
            return Result<string>.Fail("Access denied", ErrorType.Forbidden);
        }

        enrollment.InstructorNote = dto.Note;

        var result = await enrollmentRepository.UpdateEnrollment(enrollment);
        if (result == 0)
        {
            return Result<string>.Fail("Failed to update note", ErrorType.Internal);
        }

        return Result<string>.Ok("Note updated successfully");
    }

    public async Task<Result<List<GetEnrollmentDto>>> GetCourseRosterAsync(Guid courseId, string userId, string role)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<List<GetEnrollmentDto>>.Fail("Course not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && course.InstructorId != userId)
        {
            return Result<List<GetEnrollmentDto>>.Fail("Access denied", ErrorType.Forbidden);
        }

        var query = await enrollmentRepository.GetAll();
        var roster = query
            .Where(e => e.CourseId == courseId)
            .Select(e => new GetEnrollmentDto
            {
                Id = e.Id,
                EnrolledAt = e.EnrolledAt,
                CompletedAt = e.CompletedAt,
                Status = e.Status,
                ProgressPercent = e.ProgressPercent,
                CourseId = e.CourseId,
                CourseTitle = e.Course.Title,
                StudentId = e.StudentId,
                StudentName = e.Student.FullName,
                InstructorNote = e.InstructorNote
            })
            .OrderBy(e => e.StudentName)
            .ToList();

        return Result<List<GetEnrollmentDto>>.Ok(roster);
    }
}