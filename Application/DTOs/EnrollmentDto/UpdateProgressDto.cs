using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.EnrollmentDto;

public class UpdateProgressDto
{
    [Required, Range(0, 100)]
    public int ProgressPercent { get; set; }
}