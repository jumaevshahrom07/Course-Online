using Domain.Enums;

namespace Application.DTOs.AttendanceDto;

public class GetAttendanceDto
{
    public Guid Id { get; set; }
    public Guid LessonId { get; set; }
    public string LessonTitle { get; set; } = string.Empty;
    public Guid CourseId { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public DateTime SessionDate { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Note { get; set; }
    public DateTime MarkedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
