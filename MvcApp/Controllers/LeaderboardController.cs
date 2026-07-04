using Microsoft.AspNetCore.Mvc;
using MvcApp.Filters;
using MvcApp.Models.Course;
using MvcApp.Models.Leaderboard;
using MvcApp.Services;

namespace MvcApp.Controllers;

[JwtSessionAuthorize(Roles = new[] { "SuperAdmin", "Admin", "Instructor", "Student" })]
public class LeaderboardController : Controller
{
    private readonly IApiService _apiService;

    public LeaderboardController(IApiService apiService)
    {
        _apiService = apiService;
    }

    // Per-course leaderboard — Instructor/Admin/SuperAdmin see the full
    // ranked list; a Student caller gets the API's privacy-filtered version
    // automatically (same endpoint, the backend switches behavior by role).
    public async Task<IActionResult> Index(Guid courseId)
    {
        ViewData["Title"] = "Top Students";
        ViewData["ActiveMenu"] = "Leaderboard";
        ViewData["PageDescription"] = "Рейтинг студентов курса — прогресс, посещаемость, задания";

        var courseResponse = await _apiService.GetAsync<CourseDto>($"api/courses/{courseId}");
        ViewBag.Course = courseResponse.Data;
        ViewBag.CourseId = courseId;

        var response = await _apiService.GetAsync<List<LeaderboardEntryDto>>($"api/leaderboard/course/{courseId}");
        var entries = response.IsSuccess && response.Data is not null
            ? response.Data
            : new List<LeaderboardEntryDto>();

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось загрузить рейтинг.";
        }

        var myPositionResponse = await _apiService.GetAsync<MyLeaderboardPositionDto>($"api/leaderboard/course/{courseId}/my-position");
        ViewBag.MyPosition = myPositionResponse.IsSuccess ? myPositionResponse.Data : null;

        return View(entries);
    }

    // Platform-wide ranking — SuperAdmin/Admin only.
    [JwtSessionAuthorize(Roles = new[] { "SuperAdmin", "Admin" })]
    public async Task<IActionResult> Platform()
    {
        ViewData["Title"] = "Top Students — Platform";
        ViewData["ActiveMenu"] = "Leaderboard";
        ViewData["PageDescription"] = "Рейтинг студентов по всей платформе";

        var response = await _apiService.GetAsync<List<LeaderboardEntryDto>>("api/leaderboard/platform");
        var entries = response.IsSuccess && response.Data is not null
            ? response.Data
            : new List<LeaderboardEntryDto>();

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось загрузить рейтинг.";
        }

        return View(entries);
    }
}
