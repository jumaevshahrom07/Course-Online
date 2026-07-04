using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.CourseDto;

public class UpdateCourseDto
{
    [Required, MinLength(2), MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, MinLength(10), MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    [Required, Range(0, 99999.99)]
    public decimal Price { get; set; }

    [Required]
    public CourseLevel Level { get; set; }

    [Required]
    public Guid CategoryId { get; set; }

    // Optional — if omitted, the existing Status is left untouched (see
    // CourseService.UpdateAsync). Required would mean any caller that
    // doesn't yet know about this field (e.g. an older form) silently resets
    // the course back to Draft on every save, which is worse than the field
    // just being missing.
    public CourseStatus? Status { get; set; }
}