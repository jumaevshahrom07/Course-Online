namespace Application.DTOs.LessonDto;

public class GetLessonDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int Order { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid CourseId { get; set; }
    public string? VideoUrl { get; set; }
    public string? VideoFilePath { get; set; }

    // Filled in per the requesting student; ignored/false for Admin & Instructor.
    public bool IsCompleted { get; set; }
    public int WatchedSeconds { get; set; }
}