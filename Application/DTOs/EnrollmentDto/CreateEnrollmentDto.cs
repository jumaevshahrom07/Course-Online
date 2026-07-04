using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.EnrollmentDto;

public class CreateEnrollmentDto
{
    [Required]
    public Guid CourseId { get; set; }
}