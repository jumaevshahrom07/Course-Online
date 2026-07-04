namespace Application.DTOs.LeaderboardDto;

public class LeaderboardEntryDto
{
    public int Rank { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string? AvatarPath { get; set; }

    // 0-100 composite score = weighted blend of course progress, attendance,
    // and average assignment score (see LeaderboardService for the exact
    // weights) — this is what the ranking is sorted by.
    public double CompositeScore { get; set; }

    public double ProgressPercent { get; set; }
    public double AttendanceRatePercent { get; set; }
    public double AvgAssignmentScorePercent { get; set; }

    // True when this row is the requesting student themselves — lets the UI
    // highlight "you" in a course/platform leaderboard.
    public bool IsSelf { get; set; }
}
