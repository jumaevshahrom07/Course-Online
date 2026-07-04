namespace MvcApp.Models.Review;

/// <summary>Mirrors Application.DTOs.ReviewDto.GetReviewDto</summary>
public class ReviewDto
{
    public Guid Id { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public Guid CourseId { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;

    // Filled by the controller (backend DTO has no course title).
    public string CourseTitle { get; set; } = string.Empty;
}
