using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.ReviewDto;

public class ModerateReviewDto
{
    [Required]
    public ReviewStatus Status { get; set; }

    [MaxLength(300)]
    public string? Note { get; set; }
}
