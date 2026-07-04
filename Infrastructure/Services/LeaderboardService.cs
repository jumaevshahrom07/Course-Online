using Application.Common;
using Application.DTOs.LeaderboardDto;
using Application.Interfaces;
using Application.Repositories;
using Domain.Entities;
using Domain.Enums;

namespace Infrastructure.Services;

public class LeaderboardService(
    ICourseRepository courseRepository,
    IEnrollmentRepository enrollmentRepository,
    ILessonRepository lessonRepository,
    ILessonProgressRepository lessonProgressRepository,
    IAttendanceRepository attendanceRepository,
    IAssignmentRepository assignmentRepository,
    ISubmissionRepository submissionRepository) : ILeaderboardService
{
    // Composite score weights — tunable, documented here rather than buried in
    // a magic-number calculation. Progress weighted highest since it's the
    // most consistently-available signal (attendance/assignments can be N/A
    // for courses that don't use them yet).
    private const double ProgressWeight = 0.4;
    private const double AttendanceWeight = 0.3;
    private const double AssignmentWeight = 0.3;

    private static bool IsAdminTier(string role) => role is "Admin" or "SuperAdmin";

    public async Task<Result<List<LeaderboardEntryDto>>> GetPlatformLeaderboardAsync(string role)
    {
        if (!IsAdminTier(role))
        {
            return Result<List<LeaderboardEntryDto>>.Fail("Access denied", ErrorType.Forbidden);
        }

        var allEnrollments = (await enrollmentRepository.GetAll())
            .Where(e => e.Status == EnrollmentStatus.Active)
            .ToList();

        var entries = await ComputeEntriesAsync(allEnrollments, requestingStudentId: null);
        return Result<List<LeaderboardEntryDto>>.Ok(entries);
    }

    public async Task<Result<List<LeaderboardEntryDto>>> GetCourseLeaderboardAsync(Guid courseId, string userId, string role)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<List<LeaderboardEntryDto>>.Fail("Course not found", ErrorType.NotFound);
        }

        if (!IsAdminTier(role) && course.InstructorId != userId)
        {
            return Result<List<LeaderboardEntryDto>>.Fail("Access denied", ErrorType.Forbidden);
        }

        var enrollments = (await enrollmentRepository.GetAll())
            .Where(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Active)
            .ToList();

        var entries = await ComputeEntriesAsync(enrollments, requestingStudentId: null);
        return Result<List<LeaderboardEntryDto>>.Ok(entries);
    }

    public async Task<Result<List<LeaderboardEntryDto>>> GetCourseLeaderboardForStudentAsync(Guid courseId, string studentId)
    {
        var enrollment = await enrollmentRepository.GetEnrollment(
            e => e.CourseId == courseId && e.StudentId == studentId && e.Status == EnrollmentStatus.Active);
        if (enrollment is null)
        {
            return Result<List<LeaderboardEntryDto>>.Fail("You are not enrolled in this course", ErrorType.Forbidden);
        }

        var enrollments = (await enrollmentRepository.GetAll())
            .Where(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Active)
            .ToList();

        var entries = await ComputeEntriesAsync(enrollments, requestingStudentId: studentId);

        // Privacy filter (design spec 2.5): classmates who opted out are
        // removed from what this student sees, but the student's own row —
        // opted out or not — always stays so they can find themselves.
        var visible = entries.Where(e => e.IsSelf || IsShownOnLeaderboard(enrollments, e.StudentId)).ToList();

        // Re-rank after filtering so there are no gaps in the visible list.
        for (var i = 0; i < visible.Count; i++)
        {
            visible[i].Rank = i + 1;
        }

        return Result<List<LeaderboardEntryDto>>.Ok(visible);
    }

    public async Task<Result<MyLeaderboardPositionDto>> GetMyPositionAsync(Guid courseId, string studentId)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<MyLeaderboardPositionDto>.Fail("Course not found", ErrorType.NotFound);
        }

        var enrollments = (await enrollmentRepository.GetAll())
            .Where(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Active)
            .ToList();

        var self = enrollments.FirstOrDefault(e => e.StudentId == studentId);
        if (self is null)
        {
            return Result<MyLeaderboardPositionDto>.Fail("You are not enrolled in this course", ErrorType.Forbidden);
        }

        var entries = await ComputeEntriesAsync(enrollments, requestingStudentId: studentId);
        var myEntry = entries.First(e => e.IsSelf);

        return Result<MyLeaderboardPositionDto>.Ok(new MyLeaderboardPositionDto
        {
            CourseId = courseId,
            CourseTitle = course.Title,
            Rank = myEntry.Rank,
            TotalStudents = entries.Count,
            CompositeScore = myEntry.CompositeScore,
            IsHiddenFromOthers = !self.Student.ShowOnLeaderboard
        });
    }

    private static bool IsShownOnLeaderboard(List<Enrollment> enrollments, string studentId) =>
        enrollments.FirstOrDefault(e => e.StudentId == studentId)?.Student.ShowOnLeaderboard ?? false;

    // Shared scoring core for both platform-wide and single-course views —
    // takes whatever set of active enrollments defines the cohort, aggregates
    // progress/attendance/assignment signals across every course referenced
    // by those enrollments, and returns a ranked (highest score first) list.
    private async Task<List<LeaderboardEntryDto>> ComputeEntriesAsync(List<Enrollment> enrollments, string? requestingStudentId)
    {
        if (enrollments.Count == 0)
        {
            return [];
        }

        var courseIds = enrollments.Select(e => e.CourseId).Distinct().ToList();
        var studentIds = enrollments.Select(e => e.StudentId).Distinct().ToList();

        var lessonQuery = await lessonRepository.GetAll();
        var lessons = lessonQuery.Where(l => courseIds.Contains(l.CourseId)).ToList();
        var lessonIds = lessons.Select(l => l.Id).ToList();

        var progressRecords = lessonIds.Count == 0
            ? []
            : await lessonProgressRepository.GetProgressForStudentsAndLessons(studentIds, lessonIds);

        var attendanceRecords = new List<Attendance>();
        foreach (var courseId in courseIds)
        {
            attendanceRecords.AddRange(await attendanceRepository.GetByCourse(courseId));
        }

        var assignmentIds = new List<Guid>();
        var maxScoreByAssignmentId = new Dictionary<Guid, int>();
        foreach (var courseId in courseIds)
        {
            var assignments = await assignmentRepository.GetByCourse(courseId);
            foreach (var a in assignments)
            {
                assignmentIds.Add(a.Id);
                maxScoreByAssignmentId[a.Id] = a.MaxScore;
            }
        }
        var submissions = assignmentIds.Count == 0
            ? []
            : await submissionRepository.GetByAssignmentIds(assignmentIds);

        var entries = new List<LeaderboardEntryDto>();

        foreach (var studentId in studentIds)
        {
            var studentEnrollment = enrollments.First(e => e.StudentId == studentId);
            var studentCourseIds = enrollments.Where(e => e.StudentId == studentId).Select(e => e.CourseId).ToHashSet();

            // Progress: completed lessons / total lessons across this student's courses.
            var relevantLessonIds = lessons.Where(l => studentCourseIds.Contains(l.CourseId)).Select(l => l.Id).ToHashSet();
            var totalLessons = relevantLessonIds.Count;
            var completedLessons = progressRecords.Count(p => p.StudentId == studentId && relevantLessonIds.Contains(p.LessonId) && p.IsCompleted);
            var progressPercent = totalLessons == 0 ? 0 : 100.0 * completedLessons / totalLessons;

            // Attendance: Present+Late / total marked sessions across this student's courses.
            var studentAttendance = attendanceRecords.Where(a => a.StudentId == studentId).ToList();
            var totalMarked = studentAttendance.Count;
            var presentOrLate = studentAttendance.Count(a => a.Status is AttendanceStatus.Present or AttendanceStatus.Late);
            var attendanceRate = totalMarked == 0 ? 0 : 100.0 * presentOrLate / totalMarked;

            // Assignments: average (Score/MaxScore) over graded submissions only.
            var studentSubmissions = submissions
                .Where(s => s.StudentId == studentId && s.Status == SubmissionStatus.Graded && s.Score is not null)
                .ToList();
            var assignmentAvg = studentSubmissions.Count == 0
                ? 0
                : studentSubmissions.Average(s =>
                {
                    var maxScore = maxScoreByAssignmentId.GetValueOrDefault(s.AssignmentId, 100);
                    return maxScore <= 0 ? 0 : 100.0 * (s.Score ?? 0) / maxScore;
                });

            var composite =
                ProgressWeight * progressPercent +
                AttendanceWeight * attendanceRate +
                AssignmentWeight * assignmentAvg;

            entries.Add(new LeaderboardEntryDto
            {
                StudentId = studentId,
                StudentName = studentEnrollment.Student.FullName,
                AvatarPath = studentEnrollment.Student.AvatarPath,
                CompositeScore = Math.Round(composite, 1),
                ProgressPercent = Math.Round(progressPercent, 1),
                AttendanceRatePercent = Math.Round(attendanceRate, 1),
                AvgAssignmentScorePercent = Math.Round(assignmentAvg, 1),
                IsSelf = requestingStudentId is not null && studentId == requestingStudentId
            });
        }

        entries.Sort((a, b) => b.CompositeScore.CompareTo(a.CompositeScore));
        for (var i = 0; i < entries.Count; i++)
        {
            entries[i].Rank = i + 1;
        }

        return entries;
    }
}
