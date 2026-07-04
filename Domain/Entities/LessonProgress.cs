using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

// One row per (Student, Lesson). Created/updated as the student watches the
// YouTube video on the lesson page. IsCompleted only becomes true once the
// player has actually reached the "watched enough" threshold — never just
// because the page was opened.
public class LessonProgress
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    [Required]
    public string StudentId { get; set; } = string.Empty;
    public User Student { get; set; } = null!;

    // Furthest point reached in the video, in seconds. Used so re-watching
    // doesn't reset progress and so we can tell how far someone got.
    public int WatchedSeconds { get; set; } = 0;

    public bool IsCompleted { get; set; } = false;

    public DateTime? CompletedAt { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
