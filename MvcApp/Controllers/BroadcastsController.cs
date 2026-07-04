using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MvcApp.Filters;
using MvcApp.Models.Broadcast;
using MvcApp.Models.Common;
using MvcApp.Models.Course;
using MvcApp.Services;

namespace MvcApp.Controllers;

[JwtSessionAuthorize(Roles = new[] { "SuperAdmin", "Admin", "Instructor", "Student", "Moderator" })]
public class BroadcastsController : Controller
{
    private readonly IApiService _apiService;

    public BroadcastsController(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Announcements";
        ViewData["ActiveMenu"] = "Broadcasts";
        ViewData["PageDescription"] = "Объявления от платформы и преподавателей";

        var response = await _apiService.GetAsync<List<BroadcastDto>>("api/broadcasts/my?count=30");
        var feed = response.IsSuccess && response.Data is not null ? response.Data : new List<BroadcastDto>();

        var role = HttpContext.Session.GetString("Role") ?? "";
        if (role is "SuperAdmin" or "Admin" or "Instructor")
        {
            var coursesResponse = await _apiService.GetAsync<PagedResultViewModel<CourseDto>>("api/courses?page=1&pageSize=500");
            var courses = coursesResponse.Data?.Items ?? new List<CourseDto>();
            if (role == "Instructor")
            {
                var myId = HttpContext.Session.GetString("UserId");
                courses = courses.Where(c => c.InstructorId == myId).ToList();
            }
            ViewBag.Courses = new SelectList(courses, "Id", "Title");
        }

        return View(feed);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(SendBroadcastViewModel model)
    {
        var response = await _apiService.PostAsync<object>("api/broadcasts", new
        {
            title = model.Title,
            message = model.Message,
            audience = (int)model.Audience,
            courseId = model.CourseId
        });

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Объявление отправлено." : (response.ErrorMessage ?? "Не удалось отправить.");

        return RedirectToAction(nameof(Index));
    }
}
