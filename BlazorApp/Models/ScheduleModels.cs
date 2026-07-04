namespace BlazorApp.Models;

public class ScheduleSlotDto
{
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string? Location { get; set; }
}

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

public enum AttendanceStatus { Present = 1, Absent = 2, Late = 3, Excused = 4 }

public class CreateScheduleSlotRequest
{
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; } = new(18, 0);
    public TimeOnly EndTime { get; set; } = new(19, 30);
    public string? Location { get; set; }
}
