namespace Application.DTOs.AttendanceDto;

public class StudentAttendanceSummaryDto
{
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public Guid CourseId { get; set; }
    public int TotalSessions { get; set; }
    public int PresentCount { get; set; }
    public int AbsentCount { get; set; }
    public int LateCount { get; set; }
    public int ExcusedCount { get; set; }

    // Present + Late count against total sessions marked so far.
    public double AttendanceRatePercent { get; set; }

    // How many of the most recent consecutive sessions were marked Absent —
    // this is what powers the "student missed 2 in a row" alert.
    public int CurrentAbsentStreak { get; set; }

    // True when either the attendance rate is low or the student has an
    // active absence streak — surfaced in the instructor/admin risk report.
    public bool AtRisk { get; set; }
}
