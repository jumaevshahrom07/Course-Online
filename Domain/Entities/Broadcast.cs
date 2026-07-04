using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Entities;

// Design spec — "Broadcasts: SuperAdmin/Admin to everyone, Instructor to own
// students". A one-way announcement, not a chat — no replies, no per-message
// read receipts (kept simple on purpose; "read" is just "created after the
// last time I opened the feed", computed client-side by timestamp).
public class Broadcast
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MinLength(3), MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, MinLength(3), MaxLength(1000)]
    public string Message { get; set; } = string.Empty;

    [Required]
    public string SenderId { get; set; } = string.Empty;
    public User Sender { get; set; } = null!;

    [Required, MaxLength(30)]
    public string SenderRole { get; set; } = string.Empty;

    public BroadcastAudience Audience { get; set; } = BroadcastAudience.AllUsers;

    // Only set when Audience == CourseStudents — an Instructor broadcasting
    // to just the students enrolled in one of their own courses.
    public Guid? CourseId { get; set; }
    public Course? Course { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
