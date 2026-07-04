using MvcApp.Models.Course;
using MvcApp.Models.Enrollment;

namespace MvcApp.Models.Student;

/// <summary>Everything the Student self-service dashboard needs to render.</summary>
public class StudentDashboardViewModel
{
    public List<EnrollmentDto> MyEnrollments { get; set; } = new();
    public List<CourseDto> AvailableCourses { get; set; } = new();

    public int TotalEnrollments => MyEnrollments.Count;
    public int CompletedCourses => MyEnrollments.Count(e => e.Status == MvcApp.Models.Common.EnrollmentStatus.Completed);
    public int InProgressCourses => MyEnrollments.Count(e => e.Status == MvcApp.Models.Common.EnrollmentStatus.Active);

    public double AverageProgress => MyEnrollments.Count == 0
        ? 0
        : Math.Round(MyEnrollments.Average(e => e.ProgressPercent), 0);

    public HashSet<Guid> EnrolledCourseIds => MyEnrollments.Select(e => e.CourseId).ToHashSet();
}
