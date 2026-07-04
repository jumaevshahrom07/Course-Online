using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.AssignmentDto;

public class CreateAssignmentDto
{
    [Required, MinLength(3), MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MinLength(10)]
    public string Description { get; set; } = string.Empty;

    public DateTime? DueDate { get; set; }

    [Range(0, 1000)]
    public int MaxScore { get; set; } = 100;

    // Optional — ties the assignment to one lesson instead of the whole course.
    public Guid? LessonId { get; set; }

    // Draft assignments aren't visible to students yet — instructor sets this
    // true to publish immediately, or leaves it as Draft to finish it later.
    public bool Publish { get; set; }
}
