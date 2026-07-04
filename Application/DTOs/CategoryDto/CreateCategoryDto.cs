using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.CategoryDto;

public class CreateCategoryDto
{
    // Max lengths must match the DB column widths in
    // Infrastructure/Persistence/Configurations/CategoryConfiguration.cs
    // (Name: varchar(100), Description: varchar(200)) so valid input never
    // fails at SaveChanges with a "value too long" error.
    [Required, MinLength(2), MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Description { get; set; }
}