namespace Application.DTOs.ScheduleDto;

// Powers both the Instructor "Сегодня" widget and the Student "Ближайшее
// занятие" countdown (design spec 3.4/3.5) — the slot resolved to its next
// concrete calendar occurrence, not just the abstract weekly recurrence.
public class NextSessionDto
{
    public Guid ScheduleSlotId { get; set; }
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public DateTime NextOccurrenceStart { get; set; }
    public DateTime NextOccurrenceEnd { get; set; }
    public string? Location { get; set; }
    public bool IsToday { get; set; }
}
