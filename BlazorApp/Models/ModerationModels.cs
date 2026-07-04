namespace BlazorApp.Models;

public enum ReviewStatus { Visible = 1, Flagged = 2, Hidden = 3 }

public class ReviewDto
{
    public Guid Id { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public ReviewStatus Status { get; set; }
    public string? ModerationNote { get; set; }
}
