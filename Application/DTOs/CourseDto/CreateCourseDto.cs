using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.CourseDto;

public class CreateCourseDto
{
    // Max lengths must match Infrastructure/Persistence/Configurations/CourseConfiguration.cs
    // (Title: varchar(100), Description: varchar(200)) so valid input never fails at
    // SaveChanges with a "value too long" error.
    [Required, MinLength(3), MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, MinLength(10), MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    [Required, Range(0, 99999.99)]
    public decimal Price { get; set; }

    [Required]
    public CourseLevel Level { get; set; }

    [Required]
    public Guid CategoryId { get; set; }

    // Optional — defaults to Draft (matches Course.Status entity default) if
    // not sent, so existing callers that don't know about this field yet
    // keep working exactly as before.
    public CourseStatus? Status { get; set; }
}