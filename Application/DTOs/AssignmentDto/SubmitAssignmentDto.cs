using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.AssignmentDto;

public class SubmitAssignmentDto
{
    public string? Content { get; set; }

    [MaxLength(500)]
    public string? AttachmentUrl { get; set; }
}
