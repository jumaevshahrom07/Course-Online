using Application.Common;
using Application.DTOs.AttendanceDto;
using Application.Interfaces;
using Application.Repositories;
using Domain.Entities;
using Domain.Enums;

namespace Infrastructure.Services;

public class AttendanceService(
    IAttendanceRepository attendanceRepository,
    ICourseRepository courseRepository,
    ILessonRepository lessonRepository,
    IEnrollmentRepository enrollmentRepository) : IAttendanceService
{
    // Below this attendance rate (with at least one session marked) a student
    // is flagged as at-risk, even without an active absence streak.
    private const double AtRiskAttendanceThreshold = 70.0;

    // Two absences in a row is enough to flag risk / send a notification,
    // per the "student missed 2 classes in a row" requirement.
    private const int AtRiskAbsentStreak = 2;

    public async Task<Result<List<GetAttendanceDto>>> MarkBulkAsync(
        Guid courseId, Guid lessonId, string instructorId, string role, MarkAttendanceBulkDto dto)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<List<GetAttendanceDto>>.Fail("Course not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && course.InstructorId != instructorId)
        {
            return Result<List<GetAttendanceDto>>.Fail("Access denied", ErrorType.Forbidden);
        }

        var lesson = await lessonRepository.GetLesson(l => l.Id == lessonId && l.CourseId == courseId);
        if (lesson is null)
        {
            return Result<List<GetAttendanceDto>>.Fail("Lesson not found", ErrorType.NotFound);
        }

        if (dto.Records.Count == 0)
        {
            return Result<List<GetAttendanceDto>>.Fail("No attendance records provided", ErrorType.Validation);
        }

        var sessionDate = (dto.SessionDate ?? DateTime.UtcNow).Date;

        foreach (var record in dto.Records)
        {
            var enrollment = await enrollmentRepository.GetEnrollment(
                e => e.CourseId == courseId &&
                e.StudentId == record.StudentId &&
                e.Status == EnrollmentStatus.Active);

            if (enrollment is null)
            {
                // Skip students who aren't (or no longer are) actively enrolled
                // rather than failing the whole batch for one bad row.
                continue;
            }

            await attendanceRepository.Upsert(new Attendance
            {
                LessonId = lessonId,
                CourseId = courseId,
                StudentId = record.StudentId,
                Status = record.Status,
                Note = record.Note,
                SessionDate = sessionDate,
                MarkedByInstructorId = instructorId
            });
        }

        return await GetByLessonAsync(courseId, lessonId, instructorId, role);
    }

    public async Task<Result<List<GetAttendanceDto>>> GetByLessonAsync(
        Guid courseId, Guid lessonId, string userId, string role)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<List<GetAttendanceDto>>.Fail("Course not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && course.InstructorId != userId)
        {
            return Result<List<GetAttendanceDto>>.Fail("Access denied", ErrorType.Forbidden);
        }

        var records = await attendanceRepository.GetByLesson(lessonId);

        var result = records.Select(a => new GetAttendanceDto
        {
            Id = a.Id,
            LessonId = a.LessonId,
            LessonTitle = a.Lesson?.Title ?? string.Empty,
            CourseId = a.CourseId,
            StudentId = a.StudentId,
            StudentName = a.Student.FullName,
            SessionDate = a.SessionDate,
            Status = a.Status,
            Note = a.Note,
            MarkedAt = a.MarkedAt,
            UpdatedAt = a.UpdatedAt
        }).ToList();

        return Result<List<GetAttendanceDto>>.Ok(result);
    }

    public async Task<Result<StudentAttendanceSummaryDto>> GetMyAttendanceAsync(Guid courseId, string studentId)
    {
        var enrollment = await enrollmentRepository.GetEnrollment(
            e => e.CourseId == courseId && e.StudentId == studentId);

        if (enrollment is null)
        {
            return Result<StudentAttendanceSummaryDto>.Fail("You are not enrolled in this course", ErrorType.Forbidden);
        }

        var records = await attendanceRepository.GetByStudentAndCourse(studentId, courseId);
        var summary = BuildSummary(studentId, enrollment.Student.FullName, courseId, records);

        return Result<StudentAttendanceSummaryDto>.Ok(summary);
    }

    public async Task<Result<CourseAttendanceReportDto>> GetCourseReportAsync(Guid courseId, string userId, string role)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<CourseAttendanceReportDto>.Fail("Course not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && course.InstructorId != userId)
        {
            return Result<CourseAttendanceReportDto>.Fail("Access denied", ErrorType.Forbidden);
        }

        var enrollmentQuery = await enrollmentRepository.GetAll();
        var activeStudents = enrollmentQuery
            .Where(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Active)
            .ToList();

        var allRecords = await attendanceRepository.GetByCourse(courseId);

        var students = activeStudents.Select(e =>
        {
            var studentRecords = allRecords
                .Where(a => a.StudentId == e.StudentId)
                .OrderBy(a => a.Lesson.Order)
                .ToList();

            return BuildSummary(e.StudentId, e.Student.FullName, courseId, studentRecords);
        })
        .OrderByDescending(s => s.AtRisk)
        .ThenBy(s => s.AttendanceRatePercent)
        .ToList();

        return Result<CourseAttendanceReportDto>.Ok(new CourseAttendanceReportDto
        {
            CourseId = course.Id,
            CourseTitle = course.Title,
            Students = students
        });
    }

    public async Task<Result<List<AtRiskStudentDto>>> GetAtRiskStudentsAsync(string userId, string role)
    {
        if (role != "Admin" && role != "SuperAdmin" && role != "Instructor")
        {
            return Result<List<AtRiskStudentDto>>.Fail("Access denied", ErrorType.Forbidden);
        }

        var courseQuery = await courseRepository.GetAll();
        var courses = role == "Admin" || role == "SuperAdmin"
            ? courseQuery.ToList()
            : courseQuery.Where(c => c.InstructorId == userId).ToList();

        var atRisk = new List<AtRiskStudentDto>();
        var enrollmentQuery = await enrollmentRepository.GetAll();

        foreach (var course in courses)
        {
            var activeStudents = enrollmentQuery
                .Where(e => e.CourseId == course.Id && e.Status == EnrollmentStatus.Active)
                .ToList();
            if (activeStudents.Count == 0)
            {
                continue;
            }

            var records = await attendanceRepository.GetByCourse(course.Id);

            foreach (var enrollment in activeStudents)
            {
                var studentRecords = records
                    .Where(a => a.StudentId == enrollment.StudentId)
                    .OrderBy(a => a.Lesson.Order)
                    .ToList();

                var summary = BuildSummary(enrollment.StudentId, enrollment.Student.FullName, course.Id, studentRecords);
                if (!summary.AtRisk)
                {
                    continue;
                }

                var reasons = new List<string>();
                if (summary.CurrentAbsentStreak >= AtRiskAbsentStreak)
                {
                    reasons.Add($"{summary.CurrentAbsentStreak} пропусков подряд");
                }

                if (summary.TotalSessions > 0 && summary.AttendanceRatePercent < AtRiskAttendanceThreshold)
                {
                    reasons.Add($"посещаемость {summary.AttendanceRatePercent:0}%");
                }

                atRisk.Add(new AtRiskStudentDto
                {
                    StudentId = enrollment.StudentId,
                    StudentName = enrollment.Student.FullName,
                    CourseId = course.Id,
                    CourseTitle = course.Title,
                    AttendanceRatePercent = summary.AttendanceRatePercent,
                    CurrentAbsentStreak = summary.CurrentAbsentStreak,
                    ProgressPercent = enrollment.ProgressPercent,
                    Reason = string.Join("; ", reasons)
                });
            }
        }

        return Result<List<AtRiskStudentDto>>.Ok(
            atRisk.OrderByDescending(a => a.CurrentAbsentStreak)
                .ThenBy(a => a.AttendanceRatePercent)
                .ToList());
    }

    private static StudentAttendanceSummaryDto BuildSummary(
        string studentId, string studentName, Guid courseId, List<Attendance> records)
    {
        var total = records.Count;
        var present = records.Count(r => r.Status == AttendanceStatus.Present);
        var absent = records.Count(r => r.Status == AttendanceStatus.Absent);
        var late = records.Count(r => r.Status == AttendanceStatus.Late);
        var excused = records.Count(r => r.Status == AttendanceStatus.Excused);

        // Records already come ordered by lesson order (session sequence).
        // Walk backwards from the most recent session counting consecutive
        // Absent entries — Late/Excused/Present breaks the streak.
        var streak = 0;
        for (var i = records.Count - 1; i >= 0; i--)
        {
            if (records[i].Status != AttendanceStatus.Absent)
            {
                break;
            }

            streak++;
        }

        var rate = total == 0 ? 100.0 : Math.Round((present + late) * 100.0 / total, 1);
        var atRisk = total > 0 && (rate < AtRiskAttendanceThreshold || streak >= AtRiskAbsentStreak);

        return new StudentAttendanceSummaryDto
        {
            StudentId = studentId,
            StudentName = studentName,
            CourseId = courseId,
            TotalSessions = total,
            PresentCount = present,
            AbsentCount = absent,
            LateCount = late,
            ExcusedCount = excused,
            AttendanceRatePercent = rate,
            CurrentAbsentStreak = streak,
            AtRisk = atRisk
        };
    }
}
