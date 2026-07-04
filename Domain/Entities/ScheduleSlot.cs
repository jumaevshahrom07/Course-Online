using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

// One recurring weekly time slot for a course (design spec 3.4: "недельная
// сетка расписания (часы × дни)"). Deliberately a *weekly* recurring slot,
// not a per-date session — a course meets "every Tuesday 18:00-19:30" for
// the length of the term, not on N separately-scheduled dates. Attendance
// is still marked per-Lesson (see Attendance.cs), which stays independent
// of this: a Lesson is the content/video for one topic, a ScheduleSlot is
// when-and-where the live class happens.
public class ScheduleSlot
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;

    [Required, Range(0, 6)]
    public DayOfWeek DayOfWeek { get; set; }

    [Required]
    public TimeOnly StartTime { get; set; }

    [Required]
    public TimeOnly EndTime { get; set; }

    // Optional — online link (Zoom/Meet) or physical room. Free text so it
    // works for both without needing two separate fields.
    [MaxLength(200)]
    public string? Location { get; set; }

    // Term boundaries — a slot only "counts" as active between these dates.
    // Null EffectiveTo means "until further notice" (the common case).
    public DateOnly? EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
