namespace BlazorApp.Models;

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
    public Guid CourseId { get; set; }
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
    public int? Score { get; set; }
    public string? InstructorFeedback { get; set; }
    public bool HelpRequested { get; set; }
    public string? HelpRequestNote { get; set; }
}
