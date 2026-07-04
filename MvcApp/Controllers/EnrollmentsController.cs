using Microsoft.AspNetCore.Mvc;
using MvcApp.Filters;
using MvcApp.Models.Common;
using MvcApp.Models.Enrollment;
using MvcApp.Services;

namespace MvcApp.Controllers;

[JwtSessionAuthorize]
public class EnrollmentsController : Controller
{
    private readonly IApiService _apiService;

    public EnrollmentsController(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, EnrollmentStatus? status = null, string? search = null)
    {
        ViewData["Title"] = "Enrollments";
        ViewData["ActiveMenu"] = "Enrollments";
        ViewData["PageDescription"] = "Manage student enrollments and progress";

        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var query = new List<string>
        {
            $"page={page}",
            $"pageSize={pageSize}"
        };

        if (status.HasValue)
            query.Add($"status={(int)status.Value}");
        if (!string.IsNullOrWhiteSpace(search))
            query.Add($"search={Uri.EscapeDataString(search)}");

        var url = "api/enrollments?" + string.Join("&", query);

        var response = await _apiService.GetAsync<PagedResultViewModel<EnrollmentDto>>(url);

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось загрузить записи на курсы.";
        }

        var result = response.Data ?? new PagedResultViewModel<EnrollmentDto>();

        ViewBag.Status = status;
        ViewBag.StatusValue = status.HasValue ? (int)status.Value : (int?)null;
        ViewBag.Search = search;
        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;

        return View(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(Guid id, EnrollmentStatus status)
    {
        var response = await _apiService.PatchAsync<object>($"api/enrollments/{id}/status", new { status = (int)status });

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Статус записи на курс обновлён." : (response.ErrorMessage ?? "Не удалось обновить статус.");

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var response = await _apiService.DeleteAsync<object>($"api/enrollments/{id}");

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Запись на курс удалена." : (response.ErrorMessage ?? "Не удалось удалить запись.");

        return RedirectToAction(nameof(Index));
    }
}
