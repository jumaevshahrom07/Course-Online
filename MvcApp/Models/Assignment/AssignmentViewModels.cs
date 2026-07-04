using System.ComponentModel.DataAnnotations;

namespace MvcApp.Models.Assignment;

public enum AssignmentStatus { Draft = 1, Published = 2, Closed = 3 }
public enum SubmissionStatus { NotStarted = 1, InProgress = 2, Stuck = 3, Submitted = 4, Graded = 5 }

public class AssignmentDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public int MaxScore { get; set; }
    public AssignmentStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public Guid? LessonId { get; set; }
    public string? LessonTitle { get; set; }
    public string CreatedByInstructorId { get; set; } = string.Empty;
    public int SubmittedCount { get; set; }
    public int TotalStudents { get; set; }
}

public class SubmissionDto
{
    public Guid Id { get; set; }
    public Guid AssignmentId { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public SubmissionStatus Status { get; set; }
    public string? Content { get; set; }
    public string? AttachmentUrl { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public int? Score { get; set; }
    public string? InstructorFeedback { get; set; }
    public DateTime? GradedAt { get; set; }
    public bool HelpRequested { get; set; }
    public string? HelpRequestNote { get; set; }
}

public class CreateAssignmentViewModel
{
    public Guid CourseId { get; set; }

    [Required(ErrorMessage = "Title is required"), MinLength(3), MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required"), MinLength(10)]
    public string Description { get; set; } = string.Empty;

    public DateTime? DueDate { get; set; }

    [Range(0, 1000)]
    public int MaxScore { get; set; } = 100;

    public Guid? LessonId { get; set; }

    public bool Publish { get; set; }
}

public class GradeSubmissionViewModel
{
    public Guid CourseId { get; set; }
    public Guid AssignmentId { get; set; }
    public string StudentId { get; set; } = string.Empty;

    [Required, Range(0, 1000)]
    public int Score { get; set; }

    [MaxLength(2000)]
    public string? Feedback { get; set; }
}
