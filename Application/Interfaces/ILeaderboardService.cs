using Application.Common;
using Application.DTOs.LeaderboardDto;

namespace Application.Interfaces;

public interface ILeaderboardService
{
    // Platform-wide ranking across all students/courses — SuperAdmin/Admin only,
    // management view, not filtered by ShowOnLeaderboard privacy (that opt-out
    // only hides a student from *other students*, not from staff).
    Task<Result<List<LeaderboardEntryDto>>> GetPlatformLeaderboardAsync(string role);

    // One course's ranking — Instructor (own course, all students visible,
    // it's their teaching data) or Admin/SuperAdmin (any course). Student
    // callers get the privacy-filtered version via GetCourseLeaderboardForStudentAsync.
    Task<Result<List<LeaderboardEntryDto>>> GetCourseLeaderboardAsync(Guid courseId, string userId, string role);

    // Same course ranking but for a Student caller: opted-out classmates are
    // removed from the list (the student's own row stays even if they opted out).
    Task<Result<List<LeaderboardEntryDto>>> GetCourseLeaderboardForStudentAsync(Guid courseId, string studentId);

    // Compact "you're #7 of 42" widget — always visible to the student
    // regardless of their own privacy setting.
    Task<Result<MyLeaderboardPositionDto>> GetMyPositionAsync(Guid courseId, string studentId);
}
