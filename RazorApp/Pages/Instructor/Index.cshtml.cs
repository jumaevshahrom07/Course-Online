using Application.DTOs.CourseDto;
using Application.DTOs.CategoryDto;
using Application.Interfaces;
using Domain.Enums;
using Domain.Filters;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace RazorApp.Pages.Instructor;

public class Index(
    ICourseService courseService,
    ICategoryService categoryService,
    UserManager<Domain.Entities.User> userManager) : PageModel
{
    public List<GetCourseDto> MyCourses { get; set; } = new();
    public List<GetCategoryDto> Categories { get; set; } = new();

    public int TotalCourses => MyCourses.Count;
    public int PublishedCount => MyCourses.Count(c => c.Status == CourseStatus.Published);
    public int DraftCount => MyCourses.Count(c => c.Status != CourseStatus.Published);

    private string CurrentUserId =>
        userManager.GetUserId(User) ?? string.Empty;

    public async Task OnGetAsync()
    {
        // NOTE: если у CourseFilterDto есть поле InstructorId — используй его,
        // чтобы фильтрация шла на уровне БД. Здесь подстраховка через .Where(),
        // на случай если такого поля нет.
        var filter = new CourseFilterDto { Page = 1, PageSize = 1000 };
        var result = await courseService.GetAllAsync(filter);

        if (result.IsSuccess && result.Data != null)
        {
            MyCourses = result.Data.Items
                .Where(c => c.InstructorId == CurrentUserId)
                .ToList();
        }

        var catResult = await categoryService.GetAll(new CategoryFilter());
        if (catResult.IsSuccess)
        {
            Categories = catResult.Data ?? [];
        }
    }

    // ───────────────── CREATE COURSE ─────────────────
    public async Task<IActionResult> OnPostCreateCourseAsync([FromForm] CreateCourseDto input)
    {
        if (!ModelState.IsValid)
        {
            return new JsonResult(new { success = false, errors = GetErrors() });
        }

        var result = await courseService.CreateAsync(CurrentUserId, input);

        if (!result.IsSuccess)
        {
            return new JsonResult(new
            {
                success = false,
                errors = new Dictionary<string, string> { { "", result.Error ?? "Course creation failed." } }
            });
        }

        return new JsonResult(new { success = true });
    }

    // ───────────────── EDIT COURSE ─────────────────
    public async Task<IActionResult> OnPostEditCourseAsync([FromForm] Guid id, [FromForm] UpdateCourseDto input)
    {
        if (!ModelState.IsValid)
        {
            return new JsonResult(new { success = false, errors = GetErrors() });
        }

        var result = await courseService.UpdateAsync(id, CurrentUserId, "Instructor", input);

        if (!result.IsSuccess)
        {
            return new JsonResult(new
            {
                success = false,
                errors = new Dictionary<string, string> { { "", result.Error ?? "Update failed." } }
            });
        }

        return new JsonResult(new { success = true });
    }

    // ───────────────── DELETE COURSE ─────────────────
    public async Task<IActionResult> OnPostDeleteCourseAsync([FromForm] Guid id)
    {
        var result = await courseService.DeleteAsync(id, userId: CurrentUserId, role: "Instructor");

        if (!result.IsSuccess)
        {
            return new JsonResult(new { success = false, error = result.Error ?? "Delete failed." });
        }

        return new JsonResult(new { success = true });
    }

    // ───────────────── PUBLISH TOGGLE ─────────────────
    public async Task<IActionResult> OnPostPublishCourseAsync([FromForm] Guid id)
    {
        var result = await courseService.PublishAsync(id, CurrentUserId, "Instructor");

        if (!result.IsSuccess)
        {
            return new JsonResult(new { success = false, error = result.Error ?? "Publish failed." });
        }

        return new JsonResult(new { success = true });
    }

    private Dictionary<string, string> GetErrors()
    {
        return ModelState
            .Where(kv => kv.Value is { Errors.Count: > 0 })
            .ToDictionary(kv => kv.Key, kv => kv.Value!.Errors.First().ErrorMessage);
    }
}