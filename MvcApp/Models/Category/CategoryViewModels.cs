using System.ComponentModel.DataAnnotations;

namespace MvcApp.Models.Category;

/// <summary>Mirrors Application.DTOs.CategoryDto.GetCategoryDto</summary>
public class CategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class CategoryFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [MinLength(2), MaxLength(200)]
    [Display(Name = "Category Name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    [Display(Name = "Description")]
    public string? Description { get; set; }
}
