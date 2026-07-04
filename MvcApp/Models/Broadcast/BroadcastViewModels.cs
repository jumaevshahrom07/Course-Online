using System.ComponentModel.DataAnnotations;

namespace MvcApp.Models.Broadcast;

public enum BroadcastAudience { AllUsers = 1, AllStudents = 2, AllInstructors = 3, CourseStudents = 4 }

public class BroadcastDto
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

public class SendBroadcastViewModel
{
    [Required, MinLength(3), MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, MinLength(3), MaxLength(1000)]
    public string Message { get; set; } = string.Empty;

    [Required]
    public BroadcastAudience Audience { get; set; } = BroadcastAudience.AllUsers;

    public Guid? CourseId { get; set; }
}
