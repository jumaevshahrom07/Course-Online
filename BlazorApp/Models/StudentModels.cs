namespace BlazorApp.Models;

public class MyEnrollmentDto
{
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public int ProgressPercent { get; set; }
}
