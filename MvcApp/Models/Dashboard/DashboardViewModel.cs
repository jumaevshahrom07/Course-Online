namespace MvcApp.Models.Dashboard;

/// <summary>Mirrors Application.DTOs.DashboardDto.DashboardSummaryDto</summary>
public class DashboardSummaryDto
{
    public int TotalCourses { get; set; }
    public int PublishedCourses { get; set; }
    public int TotalStudents { get; set; }
    public int TotalInstructors { get; set; }
    public int TotalEnrollments { get; set; }
    public int ActiveEnrollments { get; set; }
    public int CompletedEnrollments { get; set; }
    public decimal TotalRevenue { get; set; }
    public double AveragePlatformRating { get; set; }
    public int TotalReviews { get; set; }
}

/// <summary>Mirrors Application.DTOs.DashboardDto.TopCourseDto</summary>
public class TopCourseDto
{
    public Guid CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public int EnrollmentCount { get; set; }
    public int CompletedCount { get; set; }
    public double CompletionRate { get; set; }
    public double AverageRating { get; set; }
    public decimal Revenue { get; set; }
}

/// <summary>Mirrors Application.DTOs.DashboardDto.CategoryRevenueDto</summary>
public class CategoryRevenueDto
{
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int CourseCount { get; set; }
    public int TotalStudents { get; set; }
    public decimal TotalRevenue { get; set; }
    public double AverageRating { get; set; }
}

public class DashboardViewModel
{
    public DashboardSummaryDto Summary { get; set; } = new();
    public List<TopCourseDto> TopCourses { get; set; } = new();
    public List<CategoryRevenueDto> RevenueByCategory { get; set; } = new();
}
