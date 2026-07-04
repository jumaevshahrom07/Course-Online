using System.Security.Claims;
using Application.DTOs.CourseDto;
using Application.DTOs.CategoryDto;
using Application.DTOs.UserDto;
using Application.Interfaces;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorApp.Pages.Courses;

public class Index(ICourseService courseService, ICategoryService categoryService, IUserService userService) : PageModel
{
    public List<GetCourseDto> Courses { get; set; } = new();
    public List<GetCategoryDto> Categories { get; set; } = new();
    public List<UserGetDto> Instructors { get; set; } = new();

    public async Task OnGetAsync()
    {
        // NOTE: BaseFilter is assumed to have Page/PageSize. If your CourseFilterDto
        // uses different property names, adjust here.
        var filter = new CourseFilterDto { Page = 1, PageSize = 1000 };
        var result = await courseService.GetAllAsync(filter);
        if (result.IsSuccess && result.Data != null)
        {
            Courses = result.Data.Items.ToList();
        }

        var catResult = await categoryService.GetAll(new CategoryFilter());
        if (catResult.IsSuccess)
        {
            Categories = catResult.Data ?? [];
        }

        var userResult = await userService.GetAllAsync();
        if (userResult.IsSuccess)
        {
            Instructors = (userResult.Data ?? [])
                .Where(u => u.Roles.Any(r => r.Contains("Instructor")))
                .ToList();
        }
    }

    // ───────────────── CREATE ─────────────────
    public async Task<IActionResult> OnPostCreateCourseAsync([FromForm] string instructorId, [FromForm] CreateCourseDto input)
    {
        if (string.IsNullOrWhiteSpace(instructorId))
        {
            return new JsonResult(new
            {
                success = false,
                errors = new Dictionary<string, string> { { "instructorId", "Select an instructor" } }
            });
        }

        if (!ModelState.IsValid)
        {
            return new JsonResult(new { success = false, errors = GetErrors() });
        }

        var result = await courseService.CreateAsync(instructorId, input);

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

    // ───────────────── EDIT ─────────────────
    public async Task<IActionResult> OnPostEditCourseAsync([FromForm] Guid id, [FromForm] string instructorId, [FromForm] UpdateCourseDto input)
    {
        if (!ModelState.IsValid)
        {
            return new JsonResult(new { success = false, errors = GetErrors() });
        }

        var role = User.IsInRole("Admin") ? "Admin" : "Instructor";
        var result = await courseService.UpdateAsync(id, instructorId, role, input);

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

    // ───────────────── DELETE ─────────────────
    // This folder is restricted to AdminOnly (see Program.cs AuthorizeFolder), so the
    // ownership check inside CourseService.DeleteAsync is always bypassed here anyway —
    // but we still pass the real logged-in user's id instead of a fake placeholder so the
    // audit trail / logs are accurate and behaviour stays correct if that changes later.
    public async Task<IActionResult> OnPostDeleteCourseAsync([FromForm] Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var result = await courseService.DeleteAsync(id, userId: userId, role: "Admin");

        if (!result.IsSuccess)
        {
            return new JsonResult(new { success = false, error = result.Error ?? "Delete failed." });
        }

        return new JsonResult(new { success = true });
    }

    // ───────────────── PUBLISH TOGGLE ─────────────────
    public async Task<IActionResult> OnPostPublishCourseAsync([FromForm] Guid id, [FromForm] string instructorId)
    {
        var role = User.IsInRole("Admin") ? "Admin" : "Instructor";
        var result = await courseService.PublishAsync(id, instructorId, role);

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