using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.AssignmentDto;

public class RequestHelpDto
{
    [Required, MinLength(3), MaxLength(500)]
    public string Note { get; set; } = string.Empty;
}
