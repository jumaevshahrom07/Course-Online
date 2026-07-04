using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MvcApp.Filters;
using MvcApp.Models.Category;
using MvcApp.Models.Common;
using MvcApp.Models.Course;
using MvcApp.Models.Instructor;
using MvcApp.Services;

namespace MvcApp.Controllers;

/// <summary>
/// Self-service area for Instructor accounts — own courses, own stats, create new courses.
/// Mirrors the Admin "Courses" area but is scoped to the courses owned by the logged-in
/// instructor (ownership is also enforced server-side by the WebApi).
/// </summary>
[JwtSessionAuthorize(Roles = new[] { "Instructor" })]
public class InstructorController : Controller
{
    private readonly IApiService _apiService;

    public InstructorController(IApiService apiService)
    {
        _apiService = apiService;
    }

    private void SetCommonViewData(string description = "Your courses, students and ratings")
    {
        ViewData["Title"] = "Instructor Dashboard";
        ViewData["ActiveMenu"] = "InstructorHome";
        ViewData["PageDescription"] = description;
    }

    public async Task<IActionResult> Index()
    {
        SetCommonViewData();

        var myId = HttpContext.Session.GetString("UserId");

        // The backend doesn't expose a dedicated "my courses" endpoint, so we pull a
        // generous page of all courses (the API already returns instructor info per course)
        // and keep only the ones owned by the current instructor.
        var response = await _apiService.GetAsync<PagedResultViewModel<CourseDto>>("api/courses?page=1&pageSize=200");

        var vm = new InstructorDashboardViewModel();

        if (response.IsSuccess && response.Data is not null)
        {
            vm.MyCourses = response.Data.Items
                .Where(c => c.InstructorId == myId)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();
        }
        else
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Could not load your courses.";
        }

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> CreateCourse()
    {
        SetCommonViewData("Publish a new course");
        ViewData["ButtonText"] = "Create Course";
        await LoadCategoriesDropdownAsync();
        ViewBag.Levels = new SelectList(Enum.GetValues(typeof(MvcApp.Models.Common.CourseLevel))
            .Cast<MvcApp.Models.Common.CourseLevel>(), MvcApp.Models.Common.CourseLevel.Beginner);
        return View(new CourseFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCourse(CourseFormViewModel model)
    {
        SetCommonViewData("Publish a new course");
        ViewData["ButtonText"] = "Create Course";

        if (!ModelState.IsValid)
        {
            await LoadCategoriesDropdownAsync(model.CategoryId);
            ViewBag.Levels = new SelectList(Enum.GetValues(typeof(MvcApp.Models.Common.CourseLevel))
                .Cast<MvcApp.Models.Common.CourseLevel>(), model.Level);
            return View(model);
        }

        // The instructor is taken from the JWT on the backend — the form never sends it,
        // so a student/instructor can never claim someone else's identity here.
        var response = await _apiService.PostAsync<object>("api/courses", new
        {
            title = model.Title,
            description = model.Description,
            price = model.Price,
            level = (int)model.Level,
            categoryId = model.CategoryId
        });

        if (!response.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Could not create the course.");
            await LoadCategoriesDropdownAsync(model.CategoryId);
            ViewBag.Levels = new SelectList(Enum.GetValues(typeof(MvcApp.Models.Common.CourseLevel))
                .Cast<MvcApp.Models.Common.CourseLevel>(), model.Level);
            return View(model);
        }

        TempData["SuccessMessage"] = "Course created. It stays a draft until you publish it.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(Guid id)
    {
        var response = await _apiService.PatchAsync<object>($"api/courses/{id}/publish");

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Course is now published." : (response.ErrorMessage ?? "Could not publish the course.");

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesDropdownAsync(Guid? selectedId = null)
    {
        var response = await _apiService.GetAsync<List<CategoryDto>>("api/Category");
        var categories = response.Data ?? new List<CategoryDto>();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
    }
}
