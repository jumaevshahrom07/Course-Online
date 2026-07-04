using Application.Common;
using Application.DTOs.EnrollmentDto;

namespace Application.Interfaces;

public interface IEnrollmentService
{
    Task<Result<GetEnrollmentDto>> EnrollAsync(string studentId, CreateEnrollmentDto dto);
    Task<Result<string>> CancelAsync(Guid id, string studentId, string role);
    Task<Result<string>> UpdateStatusAsync(Guid id, string role, UpdateEnrollmentStatusDto dto);
    Task<Result<string>> UpdateProgressAsync(Guid id, string studentId, UpdateProgressDto dto);
    Task<Result<List<GetEnrollmentDto>>> GetMyEnrollmentsAsync(string studentId);
    Task<Result<PagedResult<GetEnrollmentDto>>> GetAllAsync(EnrollmentFilterDto filter);

    // Instructor/Admin-only: free-text note about a student's progress on a course.
    Task<Result<string>> UpdateInstructorNoteAsync(Guid enrollmentId, string userId, string role, UpdateInstructorNoteDto dto);

    // Instructor/Admin-only: roster of a single course's active students, with notes and progress.
    Task<Result<List<GetEnrollmentDto>>> GetCourseRosterAsync(Guid courseId, string userId, string role);
}