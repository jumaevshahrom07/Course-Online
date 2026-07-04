using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.BroadcastDto;

public class CreateBroadcastDto
{
    [Required, MinLength(3), MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, MinLength(3), MaxLength(1000)]
    public string Message { get; set; } = string.Empty;

    [Required]
    public BroadcastAudience Audience { get; set; } = BroadcastAudience.AllUsers;

    // Required when Audience == CourseStudents.
    public Guid? CourseId { get; set; }
}

public class GetBroadcastDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string SenderRole { get; set; } = string.Empty;
    public BroadcastAudience Audience { get; set; }
    public string? CourseTitle { get; set; }
    public DateTime CreatedAt { get; set; }
}
