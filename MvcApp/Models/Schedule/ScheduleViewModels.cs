using System.ComponentModel.DataAnnotations;

namespace MvcApp.Models.Schedule;

public class ScheduleSlotDto
{
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public string InstructorId { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string? Location { get; set; }
    public DateOnly? EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
}

public class CreateScheduleSlotViewModel
{
    public Guid CourseId { get; set; }

    [Required]
    public DayOfWeek DayOfWeek { get; set; }

    [Required]
    public string StartTime { get; set; } = "18:00";

    [Required]
    public string EndTime { get; set; } = "19:30";

    [MaxLength(200)]
    public string? Location { get; set; }
}
