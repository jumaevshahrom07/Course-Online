using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Lesson
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MinLength(3), MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MinLength(10)]
    public string Content { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Order { get; set; }

    [Range(1, 600)]
    public int DurationMinutes { get; set; }

    // YouTube video link for this lesson (e.g. https://www.youtube.com/watch?v=XXXXXXXXXXX
    // or https://youtu.be/XXXXXXXXXXX). Optional — a lesson can be text-only.
    [MaxLength(500)]
    public string? VideoUrl { get; set; }

    // Alternative to VideoUrl — a video file uploaded directly and stored on
    // this server's disk (see IVideoUploadService), for instructors who have
    // their own video file rather than a YouTube link. If both are set,
    // VideoFilePath takes priority in the player (see LessonService mapping).
    [MaxLength(300)]
    public string? VideoFilePath { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public ICollection<LessonProgress> ProgressRecords { get; set; } = new List<LessonProgress>();
}
