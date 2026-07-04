using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Entities;

// One row per (Assignment, Student) — same modeling pattern as Attendance.
// Created lazily as NotStarted the first time a student's roster is built
// for an assignment (so the heatmap always has a cell for every enrolled
// student, not just the ones who've already submitted).
public class Submission
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid AssignmentId { get; set; }
    public Assignment Assignment { get; set; } = null!;

    [Required]
    public string StudentId { get; set; } = string.Empty;
    public User Student { get; set; } = null!;

    public SubmissionStatus Status { get; set; } = SubmissionStatus.NotStarted;

    // What the student actually turned in — free text and/or a link (to a repo,
    // a doc, a hosted file). Keeping this as plain text/URL rather than a raw
    // file upload mirrors how avatars/thumbnails are handled elsewhere (see
    // IFileService) without duplicating that infra for a first version.
    public string? Content { get; set; }

    [MaxLength(500)]
    public string? AttachmentUrl { get; set; }

    public DateTime? SubmittedAt { get; set; }

    [Range(0, 1000)]
    public int? Score { get; set; }

    [MaxLength(2000)]
    public string? InstructorFeedback { get; set; }

    public DateTime? GradedAt { get; set; }

    // "Request help" on this specific task (design spec section 2.5) — a
    // student flags they're stuck, with a short note, so the instructor sees
    // it surfaced on the heatmap (Status also gets bumped to Stuck) instead of
    // needing a separate inbox to check.
    public bool HelpRequested { get; set; }

    [MaxLength(500)]
    public string? HelpRequestNote { get; set; }
}
