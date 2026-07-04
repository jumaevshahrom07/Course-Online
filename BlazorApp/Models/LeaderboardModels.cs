namespace BlazorApp.Models;

public class LeaderboardEntryDto
{
    public int Rank { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public double CompositeScore { get; set; }
    public double ProgressPercent { get; set; }
    public double AttendanceRatePercent { get; set; }
    public double AvgAssignmentScorePercent { get; set; }
    public bool IsSelf { get; set; }
}
