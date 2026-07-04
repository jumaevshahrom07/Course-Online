namespace BlazorApp.Models;

public class CourseDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ThumbnailPath { get; set; }
    public decimal Price { get; set; }
    public string InstructorId { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int LessonCount { get; set; }
    public int EnrollmentCount { get; set; }
    public double AverageRating { get; set; }
}

public class CategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public enum CourseLevel
{
    Beginner = 1,
    Intermediate = 2,
    Advanced = 3
}

public enum CourseStatus
{
    Draft = 0,
    Published = 1,
    Archived = 2
}

public class CourseFormModel
{
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Title is required")]
    [System.ComponentModel.DataAnnotations.MinLength(3), System.ComponentModel.DataAnnotations.MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Description is required")]
    [System.ComponentModel.DataAnnotations.MinLength(10), System.ComponentModel.DataAnnotations.MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Price is required")]
    [System.ComponentModel.DataAnnotations.Range(0, 99999.99, ErrorMessage = "Price must be between 0 and 99999.99")]
    public decimal Price { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Level is required")]
    public CourseLevel Level { get; set; } = CourseLevel.Beginner;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Category is required")]
    public Guid CategoryId { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    public CourseStatus Status { get; set; } = CourseStatus.Draft;
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
}

public class LessonDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public Guid CourseId { get; set; }
    public int Order { get; set; }
}

public class EnrollmentDto
{
    public Guid Id { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public Guid CourseId { get; set; }
}
