using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.AssignmentDto;

public class UpdateAssignmentDto
{
    [Required, MinLength(3), MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MinLength(10)]
    public string Description { get; set; } = string.Empty;

    public DateTime? DueDate { get; set; }

    [Range(0, 1000)]
    public int MaxScore { get; set; } = 100;

    public AssignmentStatus Status { get; set; }
}
