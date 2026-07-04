using System.ComponentModel.DataAnnotations;
using MvcApp.Models.Common;

namespace MvcApp.Models.Course;

/// <summary>Mirrors Application.DTOs.CourseDto.GetCourseDto</summary>
public class CourseDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ThumbnailPath { get; set; }
    public decimal Price { get; set; }
    public CourseLevel Level { get; set; }
    public CourseStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string InstructorId { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public int LessonCount { get; set; }
    public int EnrollmentCount { get; set; }
    public double AverageRating { get; set; }
}

public class CourseFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [MinLength(3), MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [MinLength(10), MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Price is required")]
    [Range(0, 99999.99, ErrorMessage = "Price must be between 0 and 99999.99")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Level is required")]
    public CourseLevel Level { get; set; } = CourseLevel.Beginner;

    [Required(ErrorMessage = "Category is required")]
    [Display(Name = "Category")]
    public Guid CategoryId { get; set; }

    [Required]
    public CourseStatus Status { get; set; } = CourseStatus.Draft;
}

public class CourseFilterViewModel
{
    public string? Search { get; set; }
    public Guid? CategoryId { get; set; }
    public CourseLevel? Level { get; set; }
    public bool? IsPublished { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class CourseIndexViewModel
{
    public CourseFilterViewModel Filter { get; set; } = new();
    public PagedResultViewModel<CourseDto> Result { get; set; } = new();
}
