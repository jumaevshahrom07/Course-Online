using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Entities;

public class Review
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, Range(1, 5)]
    public int Rating { get; set; }

    [Required, MinLength(5), MaxLength(1000)]
    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;

    [Required]
    public string StudentId { get; set; } = string.Empty;
    public User Student { get; set; } = null!;

    // Design spec 2.3 — Moderator queue. Visible = shown everywhere normally.
    // Hidden = removed from public course pages but kept in the DB (not
    // deleted, so it can be restored / audited). Flagged = a student/system
    // raised a concern and it's waiting for a Moderator to look at it.
    public ReviewStatus Status { get; set; } = ReviewStatus.Visible;

    [MaxLength(300)]
    public string? ModerationNote { get; set; }
}
