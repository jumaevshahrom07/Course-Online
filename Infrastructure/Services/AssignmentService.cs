using Application.Common;
using Application.DTOs.AssignmentDto;
using Application.Interfaces;
using Application.Repositories;
using Domain.Entities;
using Domain.Enums;

namespace Infrastructure.Services;

public class AssignmentService(
    IAssignmentRepository assignmentRepository,
    ISubmissionRepository submissionRepository,
    ICourseRepository courseRepository,
    IEnrollmentRepository enrollmentRepository) : IAssignmentService
{
    private static bool IsAdminTier(string role) => role is "Admin" or "SuperAdmin";

    private static GetAssignmentDto ToDto(Assignment a, int submittedCount = 0, int totalStudents = 0) => new()
    {
        Id = a.Id,
        Title = a.Title,
        Description = a.Description,
        DueDate = a.DueDate,
        MaxScore = a.MaxScore,
        Status = a.Status,
        CreatedAt = a.CreatedAt,
        CourseId = a.CourseId,
        CourseTitle = a.Course?.Title ?? string.Empty,
        LessonId = a.LessonId,
        LessonTitle = a.Lesson?.Title,
        CreatedByInstructorId = a.CreatedByInstructorId,
        SubmittedCount = submittedCount,
        TotalStudents = totalStudents
    };

    private static GetSubmissionDto ToDto(Submission s) => new()
    {
        Id = s.Id,
        AssignmentId = s.AssignmentId,
        StudentId = s.StudentId,
        StudentName = s.Student?.FullName ?? string.Empty,
        Status = s.Status,
        Content = s.Content,
        AttachmentUrl = s.AttachmentUrl,
        SubmittedAt = s.SubmittedAt,
        Score = s.Score,
        InstructorFeedback = s.InstructorFeedback,
        GradedAt = s.GradedAt,
        HelpRequested = s.HelpRequested,
        HelpRequestNote = s.HelpRequestNote
    };

    public async Task<Result<GetAssignmentDto>> CreateAsync(Guid courseId, string instructorId, string role, CreateAssignmentDto dto)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<GetAssignmentDto>.Fail("Course not found", ErrorType.NotFound);
        }

        if (!IsAdminTier(role) && course.InstructorId != instructorId)
        {
            return Result<GetAssignmentDto>.Fail("Access denied", ErrorType.Forbidden);
        }

        var assignment = new Assignment
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            MaxScore = dto.MaxScore,
            LessonId = dto.LessonId,
            CourseId = courseId,
            CreatedByInstructorId = instructorId,
            Status = dto.Publish ? AssignmentStatus.Published : AssignmentStatus.Draft
        };

        var created = await assignmentRepository.Add(assignment);
        return Result<GetAssignmentDto>.Ok(ToDto(created));
    }

    public async Task<Result<GetAssignmentDto>> UpdateAsync(Guid assignmentId, string instructorId, string role, UpdateAssignmentDto dto)
    {
        var assignment = await assignmentRepository.GetAssignment(a => a.Id == assignmentId);
        if (assignment is null)
        {
            return Result<GetAssignmentDto>.Fail("Assignment not found", ErrorType.NotFound);
        }

        if (!IsAdminTier(role) && assignment.CreatedByInstructorId != instructorId)
        {
            return Result<GetAssignmentDto>.Fail("Access denied", ErrorType.Forbidden);
        }

        assignment.Title = dto.Title;
        assignment.Description = dto.Description;
        assignment.DueDate = dto.DueDate;
        assignment.MaxScore = dto.MaxScore;
        assignment.Status = dto.Status;

        await assignmentRepository.Update(assignment);
        return Result<GetAssignmentDto>.Ok(ToDto(assignment));
    }

    public async Task<Result<bool>> DeleteAsync(Guid assignmentId, string instructorId, string role)
    {
        var assignment = await assignmentRepository.GetAssignment(a => a.Id == assignmentId);
        if (assignment is null)
        {
            return Result<bool>.Fail("Assignment not found", ErrorType.NotFound);
        }

        if (!IsAdminTier(role) && assignment.CreatedByInstructorId != instructorId)
        {
            return Result<bool>.Fail("Access denied", ErrorType.Forbidden);
        }

        await assignmentRepository.Delete(assignment);
        return Result<bool>.Ok(true);
    }

    public async Task<Result<List<GetAssignmentDto>>> GetByCourseAsync(Guid courseId, string userId, string role)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<List<GetAssignmentDto>>.Fail("Course not found", ErrorType.NotFound);
        }

        var isStudent = role == "Student";
        if (isStudent)
        {
            var enrollment = await enrollmentRepository.GetEnrollment(
                e => e.CourseId == courseId && e.StudentId == userId && e.Status == EnrollmentStatus.Active);
            if (enrollment is null)
            {
                return Result<List<GetAssignmentDto>>.Fail("You are not enrolled in this course", ErrorType.Forbidden);
            }
        }
        else if (!IsAdminTier(role) && course.InstructorId != userId)
        {
            return Result<List<GetAssignmentDto>>.Fail("Access denied", ErrorType.Forbidden);
        }

        var assignments = await assignmentRepository.GetByCourse(courseId);
        if (isStudent)
        {
            assignments = assignments.Where(a => a.Status == AssignmentStatus.Published).ToList();
        }

        var totalStudents = isStudent ? 0 : (await enrollmentRepository.GetAll())
            .Count(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Active);

        var result = assignments
            .Select(a => ToDto(a, a.Submissions.Count(s => s.Status is SubmissionStatus.Submitted or SubmissionStatus.Graded), totalStudents))
            .ToList();

        return Result<List<GetAssignmentDto>>.Ok(result);
    }

    public async Task<Result<List<GetSubmissionDto>>> GetSubmissionsAsync(Guid assignmentId, string userId, string role)
    {
        var assignment = await assignmentRepository.GetAssignment(a => a.Id == assignmentId);
        if (assignment is null)
        {
            return Result<List<GetSubmissionDto>>.Fail("Assignment not found", ErrorType.NotFound);
        }

        if (!IsAdminTier(role) && assignment.CreatedByInstructorId != userId)
        {
            return Result<List<GetSubmissionDto>>.Fail("Access denied", ErrorType.Forbidden);
        }

        var submissions = await FillRosterAsync(assignment);
        return Result<List<GetSubmissionDto>>.Ok(submissions.Select(ToDto).ToList());
    }

    public async Task<Result<List<GetSubmissionDto>>> GetMySubmissionsAsync(string studentId)
    {
        var submissions = await submissionRepository.GetByStudent(studentId);
        return Result<List<GetSubmissionDto>>.Ok(submissions.Select(ToDto).ToList());
    }

    public async Task<Result<GetSubmissionDto>> SubmitAsync(Guid assignmentId, string studentId, SubmitAssignmentDto dto)
    {
        var assignment = await assignmentRepository.GetAssignment(a => a.Id == assignmentId);
        if (assignment is null || assignment.Status != AssignmentStatus.Published)
        {
            return Result<GetSubmissionDto>.Fail("Assignment not found", ErrorType.NotFound);
        }

        var enrollment = await enrollmentRepository.GetEnrollment(
            e => e.CourseId == assignment.CourseId && e.StudentId == studentId && e.Status == EnrollmentStatus.Active);
        if (enrollment is null)
        {
            return Result<GetSubmissionDto>.Fail("You are not enrolled in this course", ErrorType.Forbidden);
        }

        await submissionRepository.Upsert(new Submission
        {
            AssignmentId = assignmentId,
            StudentId = studentId,
            Status = SubmissionStatus.Submitted,
            Content = dto.Content,
            AttachmentUrl = dto.AttachmentUrl,
            SubmittedAt = DateTime.UtcNow,
            // A fresh submission clears any pending help request — the student
            // finished the task, so it shouldn't linger on the instructor's queue.
            HelpRequested = false
        });

        var saved = await submissionRepository.GetSubmission(s => s.AssignmentId == assignmentId && s.StudentId == studentId);
        return Result<GetSubmissionDto>.Ok(ToDto(saved!));
    }

    public async Task<Result<GetSubmissionDto>> GradeAsync(Guid assignmentId, string studentId, string userId, string role, GradeSubmissionDto dto)
    {
        var assignment = await assignmentRepository.GetAssignment(a => a.Id == assignmentId);
        if (assignment is null)
        {
            return Result<GetSubmissionDto>.Fail("Assignment not found", ErrorType.NotFound);
        }

        if (!IsAdminTier(role) && assignment.CreatedByInstructorId != userId)
        {
            return Result<GetSubmissionDto>.Fail("Access denied", ErrorType.Forbidden);
        }

        var submission = await submissionRepository.GetSubmission(
            s => s.AssignmentId == assignmentId && s.StudentId == studentId);
        if (submission is null)
        {
            return Result<GetSubmissionDto>.Fail("Submission not found", ErrorType.NotFound);
        }

        await submissionRepository.Upsert(new Submission
        {
            AssignmentId = assignmentId,
            StudentId = studentId,
            Status = SubmissionStatus.Graded,
            Score = dto.Score,
            InstructorFeedback = dto.Feedback,
            GradedAt = DateTime.UtcNow
        });

        var saved = await submissionRepository.GetSubmission(s => s.AssignmentId == assignmentId && s.StudentId == studentId);
        return Result<GetSubmissionDto>.Ok(ToDto(saved!));
    }

    public async Task<Result<GetSubmissionDto>> RequestHelpAsync(Guid assignmentId, string studentId, RequestHelpDto dto)
    {
        var assignment = await assignmentRepository.GetAssignment(a => a.Id == assignmentId);
        if (assignment is null || assignment.Status != AssignmentStatus.Published)
        {
            return Result<GetSubmissionDto>.Fail("Assignment not found", ErrorType.NotFound);
        }

        var existing = await submissionRepository.GetSubmission(
            s => s.AssignmentId == assignmentId && s.StudentId == studentId);

        await submissionRepository.Upsert(new Submission
        {
            AssignmentId = assignmentId,
            StudentId = studentId,
            // "Stuck" surfaces red on the instructor heatmap — but never
            // downgrades a submission that's already Submitted/Graded.
            Status = existing is { Status: SubmissionStatus.Submitted or SubmissionStatus.Graded }
                ? existing.Status
                : SubmissionStatus.Stuck,
            HelpRequested = true,
            HelpRequestNote = dto.Note
        });

        var saved = await submissionRepository.GetSubmission(s => s.AssignmentId == assignmentId && s.StudentId == studentId);
        return Result<GetSubmissionDto>.Ok(ToDto(saved!));
    }

    public async Task<Result<AssignmentHeatmapDto>> GetHeatmapAsync(Guid courseId, string userId, string role)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<AssignmentHeatmapDto>.Fail("Course not found", ErrorType.NotFound);
        }

        if (!IsAdminTier(role) && course.InstructorId != userId)
        {
            return Result<AssignmentHeatmapDto>.Fail("Access denied", ErrorType.Forbidden);
        }

        var assignments = await assignmentRepository.GetByCourse(courseId);
        var publishedOrClosed = assignments.Where(a => a.Status != AssignmentStatus.Draft).ToList();

        var enrollments = (await enrollmentRepository.GetAll())
            .Where(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Active)
            .ToList();

        var submissions = await submissionRepository.GetByAssignmentIds(publishedOrClosed.Select(a => a.Id).ToList());

        var heatmap = new AssignmentHeatmapDto
        {
            Assignments = publishedOrClosed
                .Select(a => new AssignmentHeatmapColumnDto { AssignmentId = a.Id, Title = a.Title, DueDate = a.DueDate })
                .ToList()
        };

        foreach (var enrollment in enrollments)
        {
            var row = new AssignmentHeatmapRowDto
            {
                StudentId = enrollment.StudentId,
                StudentName = enrollment.Student.FullName
            };

            foreach (var assignment in publishedOrClosed)
            {
                var cell = submissions.FirstOrDefault(s => s.AssignmentId == assignment.Id && s.StudentId == enrollment.StudentId);
                row.Cells[assignment.Id.ToString()] = cell?.Status ?? SubmissionStatus.NotStarted;
            }

            heatmap.Students.Add(row);
        }

        return Result<AssignmentHeatmapDto>.Ok(heatmap);
    }

    // Ensures every actively-enrolled student has a submission row for the
    // grading view, even if they never touched the assignment — so the
    // instructor sees "0/30 submitted" as 30 NotStarted rows, not a blank list.
    private async Task<List<Submission>> FillRosterAsync(Assignment assignment)
    {
        var existing = await submissionRepository.GetByAssignment(assignment.Id);
        var existingStudentIds = existing.Select(s => s.StudentId).ToHashSet();

        var enrollments = (await enrollmentRepository.GetAll())
            .Where(e => e.CourseId == assignment.CourseId && e.Status == EnrollmentStatus.Active)
            .ToList();

        var missing = enrollments.Where(e => !existingStudentIds.Contains(e.StudentId));

        var result = new List<Submission>(existing);
        foreach (var enrollment in missing)
        {
            result.Add(new Submission
            {
                AssignmentId = assignment.Id,
                StudentId = enrollment.StudentId,
                Student = enrollment.Student,
                Status = SubmissionStatus.NotStarted
            });
        }

        return result;
    }
}
