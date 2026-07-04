using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.AssignmentDto;

public class GradeSubmissionDto
{
    [Required, Range(0, 1000)]
    public int Score { get; set; }

    [MaxLength(2000)]
    public string? Feedback { get; set; }
}
