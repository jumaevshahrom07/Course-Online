namespace Domain.Enums;

// Per-student progress on one assignment. Maps directly to the Instructor Hub
// assignment heatmap colors in the design spec: NotStarted/InProgress = yellow,
// Stuck = red, Submitted/Graded = green.
public enum SubmissionStatus
{
    NotStarted = 1,
    InProgress = 2,
    Stuck = 3,
    Submitted = 4,
    Graded = 5
}
