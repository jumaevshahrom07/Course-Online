using Domain.Enums;

namespace Application.DTOs.AssignmentDto;

public class GetAssignmentDto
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

    // Only populated on the list-for-instructor view (cheap aggregate, avoids
    // an extra round-trip just to show "12/30 submitted" on a card).
    public int SubmittedCount { get; set; }
    public int TotalStudents { get; set; }
}
