namespace Application.DTOs.AttendanceDto;

public class AtRiskStudentDto
{
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public double AttendanceRatePercent { get; set; }
    public int CurrentAbsentStreak { get; set; }
    public int ProgressPercent { get; set; }
    public string Reason { get; set; } = string.Empty;
}
