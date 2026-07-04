using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.ReviewDto;

public class CreateReviewDto
{
    [Required, Range(1, 5)]
    public int Rating { get; set; }

    [Required, MinLength(5), MaxLength(200)]
    public string Comment { get; set; } = string.Empty;
}