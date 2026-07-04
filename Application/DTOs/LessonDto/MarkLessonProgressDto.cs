using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.LessonDto;

public class MarkLessonProgressDto
{
    // Furthest second reached in the player at the moment this call was made.
    [Range(0, int.MaxValue)]
    public int WatchedSeconds { get; set; }

    // Set to true by the client once the YouTube player fires the "ended"
    // state (or the watched ratio crosses the completion threshold).
    public bool IsCompleted { get; set; }
}
