using Application.Common;
using Application.DTOs.DashboardDto;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.DataContext;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class DashboardService(
    AppDbContext context,
    UserManager<User> userManager,
    IRedisCacheService redisCacheService) : IDashboardService
{
    public async Task<Result<DashboardSummaryDto>> GetSummaryAsync()
    {
        const string cacheKey = "dashboard:summary";

        var cached = await redisCacheService.GetData<DashboardSummaryDto>(cacheKey);
        if (cached is not null)
        {
            return Result<DashboardSummaryDto>.Ok(cached);
        }

        var totalCourses = await context.Courses.CountAsync();
        var publishedCourses = await context.Courses.CountAsync(c => c.Status == CourseStatus.Published);
        var totalEnrollments = await context.Enrollments.CountAsync();
        var activeEnrollments = await context.Enrollments.CountAsync(e => e.Status == EnrollmentStatus.Active);
        var completedEnrollments = await context.Enrollments.CountAsync(e => e.Status == EnrollmentStatus.Completed);
        var totalRevenue = await context.Enrollments.SumAsync(e => e.Course.Price);
        var totalReviews = await context.Reviews.CountAsync();
        var averageRating = totalReviews > 0 ? await context.Reviews.AverageAsync(r => (double)r.Rating) : 0;

        var students = await userManager.GetUsersInRoleAsync("Student");
        var instructors = await userManager.GetUsersInRoleAsync("Instructor");

        var summary = new DashboardSummaryDto
        {
            TotalCourses = totalCourses,
            PublishedCourses = publishedCourses,
            TotalStudents = students.Count,
            TotalInstructors = instructors.Count,
            TotalEnrollments = totalEnrollments,
            ActiveEnrollments = activeEnrollments,
            CompletedEnrollments = completedEnrollments,
            TotalRevenue = totalRevenue,
            AveragePlatformRating = averageRating,
            TotalReviews = totalReviews
        };

        await redisCacheService.SetData(cacheKey, summary, 5);
        return Result<DashboardSummaryDto>.Ok(summary);
    }

    public async Task<Result<List<TopCourseDto>>> GetTopCoursesAsync()
    {
        const string cacheKey = "dashboard:top_courses";

        var cached = await redisCacheService.GetData<List<TopCourseDto>>(cacheKey);
        if (cached is not null)
        {
            return Result<List<TopCourseDto>>.Ok(cached);
        }

        var topCourses = await context.Courses
            .Select(c => new TopCourseDto
            {
                CourseId = c.Id,
                Title = c.Title,
                InstructorName = c.Instructor.FullName,
                EnrollmentCount = c.Enrollments.Count,

                CompletedCount = c.Enrollments
                .Count(e => e.Status == EnrollmentStatus.Completed),

                CompletionRate = c.Enrollments.Count > 0
                ? (double)c.Enrollments
                .Count(e => e.Status == EnrollmentStatus.Completed) / c.Enrollments.Count * 100 : 0,

                AverageRating = c.Reviews.Any() ? c.Reviews.Average(r => (double)r.Rating) : 0,
                Revenue = c.Price * c.Enrollments.Count
            })
            .OrderByDescending(c => c.EnrollmentCount)
            .Take(10)
            .ToListAsync();

        await redisCacheService.SetData(cacheKey, topCourses, 30);
        return Result<List<TopCourseDto>>.Ok(topCourses);
    }

    public async Task<Result<List<MonthlyEnrollmentDto>>> GetEnrollmentsByMonthAsync()
    {
        var data = await context.Enrollments
            .Where(e => e.EnrolledAt >= DateTime.UtcNow.AddMonths(-12))
            .GroupBy(e => new { e.EnrolledAt.Year, e.EnrolledAt.Month })
            .Select(g => new MonthlyEnrollmentDto
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                NewEnrollments = g.Count(),
                Completions = g.Count(e => e.Status == EnrollmentStatus.Completed),
                Revenue = g.Sum(e => e.Course.Price)
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync();

        foreach (var item in data)
        {
            item.MonthName = new DateTime(item.Year, item.Month, 1)
                .ToString("MMMM", new System.Globalization.CultureInfo("tg-Tj"));
        }

        return Result<List<MonthlyEnrollmentDto>>.Ok(data);
    }

    public async Task<Result<List<CategoryRevenueDto>>> GetRevenueByCategoryAsync()
    {
        const string cacheKey = "dashboard:revenue_by_category";

        var cached = await redisCacheService.GetData<List<CategoryRevenueDto>>(cacheKey);
        if (cached is not null)
        {
            return Result<List<CategoryRevenueDto>>.Ok(cached);
        }

        var data = await context.Categories
            .Select(cat => new CategoryRevenueDto
            {
                CategoryId = cat.Id,
                CategoryName = cat.Name,
                CourseCount = cat.Courses.Count,
                TotalStudents = cat.Courses.Sum(c => c.Enrollments.Count),
                TotalRevenue = cat.Courses.Sum(c => c.Price * c.Enrollments.Count),
                AverageRating = cat.Courses.Any(c => c.Reviews.Any())
                    ? cat.Courses.
                    Average(c => c.Reviews
                    .Any() ? c.Reviews
                    .Average(r => (double)r.Rating) : 0) : 0
            })
            .OrderByDescending(c => c.TotalRevenue)
            .ToListAsync();

        await redisCacheService.SetData(cacheKey, data, 15);
        return Result<List<CategoryRevenueDto>>.Ok(data);
    }

    public async Task<Result<List<CompletionRateDto>>> GetCompletionRateAsync()
    {
        var data = await context.Courses
            .Where(c => c.Enrollments.Count >= 5)
            .Select(c => new CompletionRateDto
            {
                CourseId = c.Id,
                Title = c.Title,
                TotalEnrolled = c.Enrollments.Count,
                TotalCompleted = c.Enrollments
                .Count(e => e.Status == EnrollmentStatus.Completed),

                CompletionRatePercent = c.Enrollments.Count > 0
                    ? (double)c.Enrollments
                    .Count(e => e.Status == EnrollmentStatus.Completed) / c.Enrollments.Count * 100 : 0,
                AverageProgressPercent = c.Enrollments.Any()
                    ? c.Enrollments.Average(e => (double)e.ProgressPercent) : 0
            })
            .OrderByDescending(c => c.CompletionRatePercent)
            .ToListAsync();

        return Result<List<CompletionRateDto>>.Ok(data);
    }

    public async Task<Result<InstructorStatsDto>> GetInstructorStatsAsync(string instructorId)
    {
        var instructor = await userManager.FindByIdAsync(instructorId);
        if (instructor is null)
        {
            return Result<InstructorStatsDto>.Fail("Instructor not found", ErrorType.NotFound);
        }

        var courses = await context.Courses
            .Where(c => c.InstructorId == instructorId)
            .ToListAsync();

        var courseIds = courses.Select(c => c.Id).ToList();

        var totalStudents = await context.Enrollments
            .Where(e => courseIds.Contains(e.CourseId))
            .CountAsync();

        var totalReviews = await context.Reviews
            .Where(r => courseIds.Contains(r.CourseId))
            .CountAsync();

        var averageRating = totalReviews > 0
            ? await context.Reviews
                .Where(r => courseIds.Contains(r.CourseId))
                .AverageAsync(r => (double)r.Rating) : 0;

        var totalRevenue = await context.Enrollments
            .Where(e => courseIds.Contains(e.CourseId))
            .SumAsync(e => e.Course.Price);

        var topCourses = await context.Courses
            .Where(c => c.InstructorId == instructorId)
            .Select(c => new TopCourseDto
            {
                CourseId = c.Id,
                Title = c.Title,
                InstructorName = instructor.FullName,
                EnrollmentCount = c.Enrollments.Count,

                CompletedCount = c.Enrollments
                .Count(e => e.Status == EnrollmentStatus.Completed),

                CompletionRate = c.Enrollments.Count > 0
                    ? (double)c.Enrollments
                    .Count(e => e.Status == EnrollmentStatus.Completed) / c.Enrollments.Count * 100 : 0,

                AverageRating = c.Reviews
                .Any() ? c.Reviews
                .Average(r => (double)r.Rating) : 0,

                Revenue = c.Price * c.Enrollments.Count
            })
            .OrderByDescending(c => c.EnrollmentCount)
            .Take(3)
            .ToListAsync();

        var enrollmentTrend = await context.Enrollments
            .Where(e => courseIds.Contains(e.CourseId) &&
                   e.EnrolledAt >= DateTime.UtcNow.AddMonths(-6))
            .GroupBy(e => new { e.EnrolledAt.Year, e.EnrolledAt.Month })
            .Select(g => new MonthlyEnrollmentDto
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                NewEnrollments = g.Count(),
                Completions = g.Count(e => e.Status == EnrollmentStatus.Completed),
                Revenue = g.Sum(e => e.Course.Price)
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync();

        var stats = new InstructorStatsDto
        {
            InstructorName = instructor.FullName,
            CourseCount = courses.Count,
            PublishedCourseCount = courses.Count(c => c.Status == CourseStatus.Published),
            TotalStudents = totalStudents,
            TotalReviews = totalReviews,
            AverageRating = averageRating,
            TotalRevenue = totalRevenue,
            TopCourses = topCourses,
            EnrollmentTrend = enrollmentTrend
        };

        return Result<InstructorStatsDto>.Ok(stats);
    }

    public async Task<Result<StudentsProgressSummaryDto>> GetStudentsProgressAsync()
    {
        var students = await userManager.GetUsersInRoleAsync("Student");
        var studentIds = students.Select(s => s.Id).ToList();

        var studentsWithActive = await context.Enrollments
            .Where(e => studentIds.Contains(e.StudentId) && e.Status == EnrollmentStatus.Active)
            .Select(e => e.StudentId)
            .Distinct()
            .CountAsync();

        var studentsCompleted = await context.Enrollments
            .Where(e => studentIds.Contains(e.StudentId) && e.Status == EnrollmentStatus.Completed)
            .Select(e => e.StudentId)
            .Distinct()
            .CountAsync();

        var studentsEnrolled = await context.Enrollments
            .Where(e => studentIds.Contains(e.StudentId))
            .Select(e => e.StudentId)
            .Distinct()
            .CountAsync();

        var studentsNeverStarted = students.Count - studentsEnrolled;

        var avgCoursesPerStudent = students.Count > 0
            ? (double)await context.Enrollments.Where(e => studentIds.Contains(e.StudentId)).CountAsync() / students.Count : 0;

        var topStudents = await context.Enrollments
            .Where(e => studentIds.Contains(e.StudentId))
            .GroupBy(e => e.StudentId)
            .Select(g => new StudentProgressDto
            {
                StudentId = g.Key,
                FullName = g.First().Student.FullName,
                CompletedCourses = g.Count(e => e.Status == EnrollmentStatus.Completed),
                ActiveEnrollments = g.Count(e => e.Status == EnrollmentStatus.Active),
                AverageProgress = g.Average(e => (double)e.ProgressPercent)
            })
            .OrderByDescending(s => s.CompletedCourses)
            .Take(5)
            .ToListAsync();

        return Result<StudentsProgressSummaryDto>.Ok(new StudentsProgressSummaryDto
        {
            TotalStudents = students.Count,
            StudentsWithActiveEnrollment = studentsWithActive,
            StudentsCompletedAtLeastOne = studentsCompleted,
            StudentsNeverStarted = studentsNeverStarted,
            AverageCoursesPerStudent = avgCoursesPerStudent,
            TopActiveStudents = topStudents
        });
    }

    public async Task<Result<RatingsDistributionDto>> GetRatingsDistributionAsync()
    {
        const string cacheKey = "dashboard:ratings_distribution";

        var cached = await redisCacheService.GetData<RatingsDistributionDto>(cacheKey);
        if (cached is not null)
        {
            return Result<RatingsDistributionDto>.Ok(cached);
        }

        var distribution = await context.Reviews
            .GroupBy(r => r.Rating)
            .Select(g => new { Rating = g.Key, Count = g.Count() })
            .ToListAsync();

        var totalReviews = distribution.Sum(d => d.Count);
        var averageRating = totalReviews > 0
            ? distribution.Sum(d => d.Rating * d.Count) / (double)totalReviews
            : 0;

        var result = new RatingsDistributionDto
        {
            OneStar = distribution.FirstOrDefault(d => d.Rating == 1)?.Count ?? 0,
            TwoStars = distribution.FirstOrDefault(d => d.Rating == 2)?.Count ?? 0,
            ThreeStars = distribution.FirstOrDefault(d => d.Rating == 3)?.Count ?? 0,
            FourStars = distribution.FirstOrDefault(d => d.Rating == 4)?.Count ?? 0,
            FiveStars = distribution.FirstOrDefault(d => d.Rating == 5)?.Count ?? 0,
            AverageRating = averageRating,
            TotalReviews = totalReviews
        };

        await redisCacheService.SetData(cacheKey, result, 15);

        return Result<RatingsDistributionDto>.Ok(result);
    }
}