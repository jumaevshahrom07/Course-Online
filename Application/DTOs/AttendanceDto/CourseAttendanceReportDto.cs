namespace Application.DTOs.AttendanceDto;

public class CourseAttendanceReportDto
{
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public List<StudentAttendanceSummaryDto> Students { get; set; } = [];
}
