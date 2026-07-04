using MvcApp.Models.Common;
using MvcApp.Models.Course;

namespace MvcApp.Models.Instructor;

/// <summary>Everything the Instructor self-service dashboard needs to render.</summary>
public class InstructorDashboardViewModel
{
    public List<CourseDto> MyCourses { get; set; } = new();

    public int TotalCourses => MyCourses.Count;
    public int PublishedCourses => MyCourses.Count(c => c.Status == CourseStatus.Published);
    public int DraftCourses => TotalCourses - PublishedCourses;
    public int TotalStudents => MyCourses.Sum(c => c.EnrollmentCount);

    public double AverageRating
    {
        get
        {
            var rated = MyCourses.Where(c => c.AverageRating > 0).ToList();
            return rated.Count == 0 ? 0 : Math.Round(rated.Average(c => c.AverageRating), 1);
        }
    }
}
