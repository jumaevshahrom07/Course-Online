using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.AttendanceDto;

public class MarkAttendanceDto
{
    [Required]
    public string StudentId { get; set; } = string.Empty;

    [Required]
    public AttendanceStatus Status { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }
}
