using Application.Common;
using Application.DTOs.EnrollmentDto;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorApp.Pages.Enrollments;

public class Index(IEnrollmentService enrollmentService) : PageModel
{
    public IReadOnlyList<GetEnrollmentDto> Enrollments { get; set; } = new List<GetEnrollmentDto>();
    public int TotalCount { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    public async Task OnGetAsync(int page = 1)
    {
        CurrentPage = page < 1 ? 1 : page;

        var result = await enrollmentService.GetAllAsync(new EnrollmentFilterDto
        {
            Page = CurrentPage,
            PageSize = PageSize
        });

        if (result.IsSuccess && result.Data != null)
        {
            Enrollments = result.Data.Items;
            TotalCount = result.Data.TotalCount;
        }
    }

    // AJAX delete enrollment
    public async Task<IActionResult> OnPostDeleteAsync([FromForm] Guid id)
    {
        // Use CancelAsync — studentId = "admin" (admin override)
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "";
        var role = User.IsInRole("Admin") ? "Admin" : "Student";
        var result = await enrollmentService.CancelAsync(id, userId, role);

        if (!result.IsSuccess)
            return new JsonResult(new { success = false, error = result.Error ?? "Ошибка удаления." });

        return new JsonResult(new { success = true });
    }
}