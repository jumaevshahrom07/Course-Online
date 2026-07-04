using Application.Common;
using Application.DTOs.AssignmentDto;

namespace Application.Interfaces;

public interface IAssignmentService
{
    // Instructor (own course) / Admin / SuperAdmin create+manage assignments.
    Task<Result<GetAssignmentDto>> CreateAsync(Guid courseId, string instructorId, string role, CreateAssignmentDto dto);
    Task<Result<GetAssignmentDto>> UpdateAsync(Guid assignmentId, string instructorId, string role, UpdateAssignmentDto dto);
    Task<Result<bool>> DeleteAsync(Guid assignmentId, string instructorId, string role);

    // Course's assignment list — Instructor/Admin see Draft+Published+Closed
    // with submission counts, Student only sees Published ones.
    Task<Result<List<GetAssignmentDto>>> GetByCourseAsync(Guid courseId, string userId, string role);

    // All submissions for one assignment (instructor/admin grading view) —
    // always one row per enrolled student, missing ones filled as NotStarted.
    Task<Result<List<GetSubmissionDto>>> GetSubmissionsAsync(Guid assignmentId, string userId, string role);

    // A student's own submissions across all courses ("My assignments").
    Task<Result<List<GetSubmissionDto>>> GetMySubmissionsAsync(string studentId);

    Task<Result<GetSubmissionDto>> SubmitAsync(Guid assignmentId, string studentId, SubmitAssignmentDto dto);
    Task<Result<GetSubmissionDto>> GradeAsync(Guid assignmentId, string studentId, string userId, string role, GradeSubmissionDto dto);
    Task<Result<GetSubmissionDto>> RequestHelpAsync(Guid assignmentId, string studentId, RequestHelpDto dto);

    // Assignment × Student heatmap for one course (Instructor Hub, design spec 3.4).
    Task<Result<AssignmentHeatmapDto>> GetHeatmapAsync(Guid courseId, string userId, string role);
}
