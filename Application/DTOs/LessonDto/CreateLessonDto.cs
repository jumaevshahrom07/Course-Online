using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.LessonDto;

public class CreateLessonDto
{
    [Required, MinLength(3), MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MinLength(10)]
    public string Content { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Order { get; set; }

    [Range(1, 600)]
    public int DurationMinutes { get; set; }

    [Url, MaxLength(500)]
    public string? VideoUrl { get; set; }
}
