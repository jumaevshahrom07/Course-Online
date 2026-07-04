using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Entities;

// One task an Instructor sets for a course (optionally scoped to a single
// Lesson). Students each get exactly one Submission against it (see
// Submission.cs) — the assignment itself holds no per-student state.
public class Assignment
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MinLength(3), MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MinLength(10)]
    public string Description { get; set; } = string.Empty;

    public DateTime? DueDate { get; set; }

    [Range(0, 1000)]
    public int MaxScore { get; set; } = 100;

    public AssignmentStatus Status { get; set; } = AssignmentStatus.Draft;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;

    // Optional — an assignment can belong to a specific lesson ("homework for
    // lesson 3") or stand alone at the course level (a project, a final essay).
    public Guid? LessonId { get; set; }
    public Lesson? Lesson { get; set; }

    [Required]
    public string CreatedByInstructorId { get; set; } = string.Empty;
    public User CreatedByInstructor { get; set; } = null!;

    public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
}
