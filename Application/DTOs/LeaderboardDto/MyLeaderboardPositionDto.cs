namespace Application.DTOs.LeaderboardDto;

// Powers the compact "Вы #7 из 42 в группе" widget (design spec 3.5) — a
// student's own position without exposing the full ranked list, since the
// full leaderboard is a separate page per the same spec ("не давить").
public class MyLeaderboardPositionDto
{
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public int Rank { get; set; }
    public int TotalStudents { get; set; }
    public double CompositeScore { get; set; }

    // True if the student has opted out via ShowOnLeaderboard — they can
    // still see their own position, it just isn't shown to others.
    public bool IsHiddenFromOthers { get; set; }
}
