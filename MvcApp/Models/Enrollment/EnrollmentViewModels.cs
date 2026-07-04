using MvcApp.Models.Common;

namespace MvcApp.Models.Enrollment;

/// <summary>Mirrors Application.DTOs.EnrollmentDto.GetEnrollmentDto</summary>
public class EnrollmentDto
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
}
