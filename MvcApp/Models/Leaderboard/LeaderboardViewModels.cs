namespace MvcApp.Models.Leaderboard;

public class LeaderboardEntryDto
{
    public int Rank { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string? AvatarPath { get; set; }
    public double CompositeScore { get; set; }
    public double ProgressPercent { get; set; }
    public double AttendanceRatePercent { get; set; }
    public double AvgAssignmentScorePercent { get; set; }
    public bool IsSelf { get; set; }
}

public class MyLeaderboardPositionDto
{
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public int Rank { get; set; }
    public int TotalStudents { get; set; }
    public double CompositeScore { get; set; }
    public bool IsHiddenFromOthers { get; set; }
}
