using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using MvcApp.Filters;
using MvcApp.Models.Course;
using MvcApp.Models.Schedule;
using MvcApp.Services;

namespace MvcApp.Controllers;

[JwtSessionAuthorize(Roles = new[] { "SuperAdmin", "Admin", "Instructor" })]
public class ScheduleController : Controller
{
    private readonly IApiService _apiService;

    public ScheduleController(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index(Guid courseId)
    {
        ViewData["Title"] = "Schedule";
        ViewData["ActiveMenu"] = "Schedule";
        ViewData["PageDescription"] = "Недельная сетка занятий по курсу";

        var courseResponse = await _apiService.GetAsync<CourseDto>($"api/courses/{courseId}");
        ViewBag.Course = courseResponse.Data;

        var response = await _apiService.GetAsync<List<ScheduleSlotDto>>($"api/courses/{courseId}/schedule");
        var slots = response.IsSuccess && response.Data is not null
            ? response.Data
            : new List<ScheduleSlotDto>();

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось загрузить расписание.";
        }

        ViewBag.CourseId = courseId;
        return View(slots);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateScheduleSlotViewModel model)
    {
        if (!TimeOnly.TryParse(model.StartTime, CultureInfo.InvariantCulture, out var start) ||
            !TimeOnly.TryParse(model.EndTime, CultureInfo.InvariantCulture, out var end))
        {
            TempData["ErrorMessage"] = "Неверный формат времени.";
            return RedirectToAction(nameof(Index), new { courseId = model.CourseId });
        }

        var response = await _apiService.PostAsync<ScheduleSlotDto>($"api/courses/{model.CourseId}/schedule", new
        {
            dayOfWeek = (int)model.DayOfWeek,
            startTime = start.ToString("HH:mm:ss"),
            endTime = end.ToString("HH:mm:ss"),
            location = model.Location
        });

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Занятие добавлено в расписание." : (response.ErrorMessage ?? "Не удалось добавить занятие.");

        return RedirectToAction(nameof(Index), new { courseId = model.CourseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid courseId, Guid slotId)
    {
        var response = await _apiService.DeleteAsync<object>($"api/courses/{courseId}/schedule/{slotId}");
        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Занятие удалено." : (response.ErrorMessage ?? "Не удалось удалить занятие.");
        return RedirectToAction(nameof(Index), new { courseId });
    }
}
