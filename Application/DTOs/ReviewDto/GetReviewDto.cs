using Domain.Enums;

namespace Application.DTOs.ReviewDto;

public class GetReviewDto
{
    public Guid Id { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public ReviewStatus Status { get; set; } = ReviewStatus.Visible;
    public string? ModerationNote { get; set; }
}