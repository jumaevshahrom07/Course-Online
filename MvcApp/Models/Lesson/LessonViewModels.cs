using System.ComponentModel.DataAnnotations;

namespace MvcApp.Models.Lesson;

/// <summary>Mirrors Application.DTOs.LessonDto.GetLessonDto</summary>
public class LessonDto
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
    public bool IsCompleted { get; set; }
    public int WatchedSeconds { get; set; }

    // Filled in client-side by the MVC controller since the backend DTO has no course title.
    public string CourseTitle { get; set; } = string.Empty;

    // Filled in client-side too — VideoFilePath is a relative path
    // ("/uploads/videos/xxx.mp4"); the browser needs the full WebApi URL
    // since MvcApp and WebApi run on different ports.
    public string? VideoFileUrl { get; set; }
}

public class LessonFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Course is required")]
    [Display(Name = "Course")]
    public Guid CourseId { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [MinLength(3), MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Content is required")]
    [MinLength(10)]
    public string Content { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Order must be at least 1")]
    [Display(Name = "Order Number")]
    public int Order { get; set; } = 1;

    [Range(1, 600, ErrorMessage = "Duration must be between 1 and 600 minutes")]
    [Display(Name = "Duration (minutes)")]
    public int DurationMinutes { get; set; } = 10;

    [Display(Name = "YouTube Video URL")]
    [Url(ErrorMessage = "Enter a valid URL")]
    public string? VideoUrl { get; set; }
}
