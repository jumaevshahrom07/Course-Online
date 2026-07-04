using Domain.Enums;

namespace Application.DTOs.EnrollmentDto;

public class GetEnrollmentDto
{
    public Guid Id { get; set; }
    public DateTime EnrolledAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public EnrollmentStatus Status { get; set; }
    public int ProgressPercent { get; set; }
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;

    // Only populated when the caller is the course's Instructor or an Admin —
    // service layer strips it out for students.
    public string? InstructorNote { get; set; }
}