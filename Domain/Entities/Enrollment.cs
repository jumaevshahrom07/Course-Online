using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Entities;

public class Enrollment
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedAt { get; set; }

    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

    [Range(0, 100)]
    public int ProgressPercent { get; set; } = 0;

    [Required]
    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;

    [Required]
    public string StudentId { get; set; } = string.Empty;
    public User Student { get; set; } = null!;

    // Free-text note the instructor keeps about this student's progress on
    // this course, e.g. "плохо даётся ООП, нужно повторить". Only visible to
    // the instructor of the course and to Admins — never to the student.
    [MaxLength(1000)]
    public string? InstructorNote { get; set; }
}
