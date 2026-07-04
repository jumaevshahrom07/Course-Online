namespace Domain.Enums;

// Publication state of the assignment itself (instructor side), separate from
// SubmissionStatus which tracks each student's progress on it.
public enum AssignmentStatus
{
    Draft = 1,
    Published = 2,
    Closed = 3
}
