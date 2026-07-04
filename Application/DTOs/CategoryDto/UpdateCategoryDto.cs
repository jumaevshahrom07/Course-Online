using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.CategoryDto;

public class UpdateCategoryDto
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    // Matches Infrastructure/Persistence/Configurations/CategoryConfiguration.cs (varchar(200))
    [MaxLength(200)]
    public string? Description { get; set; }
}