using Application.DTOs.CourseDto;
using Application.DTOs.CategoryDto;
using Application.DTOs.EnrollmentDto;
using Application.Interfaces;
using Domain.Enums;
using Domain.Filters;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorApp.Pages.Student;

public class Index(
    ICourseService courseService,
    ICategoryService categoryService,
    IEnrollmentService enrollmentService,
    UserManager<Domain.Entities.User> userManager) : PageModel
{
    public List<GetCourseDto> AvailableCourses { get; set; } = new();
    public List<GetCourseDto> MyCourses { get; set; } = new();
    public List<GetCategoryDto> Categories { get; set; } = new();
    public List<Guid> EnrolledCourseIds { get; set; } = new();

    private string CurrentUserId =>
        userManager.GetUserId(User) ?? string.Empty;

    public async Task OnGetAsync()
    {
        var filter = new CourseFilterDto { Page = 1, PageSize = 1000 };
        var result = await courseService.GetAllAsync(filter);

        var allPublished = result.IsSuccess && result.Data != null
            ? result.Data.Items.Where(c => c.Status == CourseStatus.Published).ToList()
            : new List<GetCourseDto>();

        var myEnrollments = await enrollmentService.GetMyEnrollmentsAsync(CurrentUserId);

        if (myEnrollments.IsSuccess && myEnrollments.Data != null)
        {
            EnrolledCourseIds = myEnrollments.Data.Select(e => e.CourseId).ToList();
        }

        MyCourses = allPublished.Where(c => EnrolledCourseIds.Contains(c.Id)).ToList();
        AvailableCourses = allPublished.Where(c => !EnrolledCourseIds.Contains(c.Id)).ToList();

        var catResult = await categoryService.GetAll(new CategoryFilter());
        if (catResult.IsSuccess)
        {
            Categories = catResult.Data ?? [];
        }
    }

    // ───────────────── ENROLL ─────────────────
    public async Task<IActionResult> OnPostEnrollAsync([FromForm] Guid courseId)
    {
        var dto = new CreateEnrollmentDto { CourseId = courseId };
        var result = await enrollmentService.EnrollAsync(CurrentUserId, dto);

        if (!result.IsSuccess)
        {
            return new JsonResult(new { success = false, error = result.Error ?? "Enrollment failed." });
        }

        return new JsonResult(new { success = true });
    }
}