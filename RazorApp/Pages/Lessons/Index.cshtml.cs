using System.Security.Claims;
using Application.DTOs.LessonDto;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorApp.Pages.Lessons;

public class Index(ILessonService lessonService) : PageModel
{
    public List<GetLessonDto> Lessons { get; set; } = new();
    public Guid CourseId { get; set; }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    private string CurrentRole => User.IsInRole("Admin") ? "Admin" : "Instructor";

    public async Task<IActionResult> OnGetAsync(Guid courseId)
    {
        if (courseId == Guid.Empty)
        {
            return RedirectToPage("/Courses/Index");
        }

        CourseId = courseId;

        var result = await lessonService.GetAllAsync(courseId, CurrentUserId, CurrentRole);
        if (result.IsSuccess && result.Data != null)
        {
            Lessons = result.Data.OrderBy(l => l.Order).ToList();
        }

        return Page();
    }

    // ───────────────── CREATE ─────────────────
    public async Task<IActionResult> OnPostCreateLessonAsync([FromForm] Guid courseId, [FromForm] CreateLessonDto input)
    {
        if (!ModelState.IsValid)
        {
            return new JsonResult(new { success = false, errors = GetErrors() });
        }

        var result = await lessonService.CreateAsync(courseId, CurrentUserId, CurrentRole, input);

        if (!result.IsSuccess)
        {
            return new JsonResult(new
            {
                success = false,
                errors = new Dictionary<string, string> { { "", result.Error ?? "Lesson creation failed." } }
            });
        }

        return new JsonResult(new { success = true });
    }

    // ───────────────── EDIT ─────────────────
    public async Task<IActionResult> OnPostEditLessonAsync([FromForm] Guid courseId, [FromForm] Guid id, [FromForm] UpdateLessonDto input)
    {
        if (!ModelState.IsValid)
        {
            return new JsonResult(new { success = false, errors = GetErrors() });
        }

        var result = await lessonService.UpdateAsync(courseId, id, CurrentUserId, CurrentRole, input);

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
    public async Task<IActionResult> OnPostDeleteLessonAsync([FromForm] Guid courseId, [FromForm] Guid id)
    {
        var result = await lessonService.DeleteAsync(courseId, id, CurrentUserId, CurrentRole);

        if (!result.IsSuccess)
        {
            return new JsonResult(new { success = false, error = result.Error ?? "Delete failed." });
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