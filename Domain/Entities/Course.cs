using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Entities;

public class Course
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MinLength(3), MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, MinLength(10), MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ThumbnailPath { get; set; }

    [Required, Range(0, 99999.99)]
    public decimal Price { get; set; }

    [Required]
    public CourseLevel Level { get; set; }

    public CourseStatus Status { get; set; } = CourseStatus.Draft;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    [Required]
    public string InstructorId { get; set; } = string.Empty;
    public User Instructor { get; set; } = null!;

    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
