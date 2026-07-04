using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.EnrollmentDto;

public class UpdateInstructorNoteDto
{
    [MaxLength(1000)]
    public string? Note { get; set; }
}
