using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.EnrollmentDto;

public class UpdateEnrollmentStatusDto
{
    [Required]
    public EnrollmentStatus Status { get; set; }
}
