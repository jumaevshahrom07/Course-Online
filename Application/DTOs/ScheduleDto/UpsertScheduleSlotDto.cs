using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.ScheduleDto;

public class UpsertScheduleSlotDto
{
    [Required, Range(0, 6)]
    public DayOfWeek DayOfWeek { get; set; }

    [Required]
    public TimeOnly StartTime { get; set; }

    [Required]
    public TimeOnly EndTime { get; set; }

    [MaxLength(200)]
    public string? Location { get; set; }

    public DateOnly? EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
}
