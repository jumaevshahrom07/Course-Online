using Domain.Enums;

namespace Application.DTOs.AssignmentDto;

public class GetSubmissionDto
{
    public Guid Id { get; set; }
    public Guid AssignmentId { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public SubmissionStatus Status { get; set; }
    public string? Content { get; set; }
    public string? AttachmentUrl { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public int? Score { get; set; }
    public string? InstructorFeedback { get; set; }
    public DateTime? GradedAt { get; set; }
    public bool HelpRequested { get; set; }
    public string? HelpRequestNote { get; set; }
}
