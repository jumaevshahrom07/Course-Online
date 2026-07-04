using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Entities;

// One row per (Student, Lesson) — marked by the instructor for a given class
// session (a Lesson is treated as one scheduled session). Separate from
// LessonProgress on purpose: LessonProgress is the student's own video-watch
// signal, Attendance is the instructor's record of whether the student showed
// up, and the two can legitimately disagree (e.g. present in class but hasn't
// watched the recap video yet).
public class Attendance
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    // Denormalized so course-wide attendance reports don't need to join
    // through Lessons every time. Always kept equal to Lesson.CourseId.
    [Required]
    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;

    [Required]
    public string StudentId { get; set; } = string.Empty;
    public User Student { get; set; } = null!;

    [Required]
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Absent;

    // Calendar date of the session this record refers to. Kept separate from
    // MarkedAt because an instructor might mark attendance a day later.
    public DateTime SessionDate { get; set; } = DateTime.UtcNow.Date;

    [MaxLength(500)]
    public string? Note { get; set; }

    [Required]
    public string MarkedByInstructorId { get; set; } = string.Empty;
    public User MarkedByInstructor { get; set; } = null!;

    public DateTime MarkedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
