using Application.Common;
using Application.DTOs.AttendanceDto;

namespace Application.Interfaces;

public interface IAttendanceService
{
    // Instructor/Admin marks attendance for the whole class in one call.
    Task<Result<List<GetAttendanceDto>>> MarkBulkAsync(
        Guid courseId, Guid lessonId, string instructorId, string role, MarkAttendanceBulkDto dto);

    // Attendance records for a single lesson/session (instructor/admin view).
    Task<Result<List<GetAttendanceDto>>> GetByLessonAsync(
        Guid courseId, Guid lessonId, string userId, string role);

    // A student's own attendance summary for a course.
    Task<Result<StudentAttendanceSummaryDto>> GetMyAttendanceAsync(Guid courseId, string studentId);

    // Full per-student attendance report for a course (instructor/admin).
    Task<Result<CourseAttendanceReportDto>> GetCourseReportAsync(Guid courseId, string userId, string role);

    // Students at risk (low attendance and/or absence streak) across the
    // instructor's own courses, or across the whole platform for Admin.
    Task<Result<List<AtRiskStudentDto>>> GetAtRiskStudentsAsync(string userId, string role);
}
