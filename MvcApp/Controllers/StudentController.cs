using Microsoft.AspNetCore.Mvc;
using MvcApp.Filters;
using MvcApp.Models.Common;
using MvcApp.Models.Course;
using MvcApp.Models.Enrollment;
using MvcApp.Models.Student;
using MvcApp.Services;

namespace MvcApp.Controllers;

/// <summary>
/// Self-service area for Student accounts — "My Learning" (own enrollments + progress)
/// and a small catalog of published courses to enroll into.
/// </summary>
[JwtSessionAuthorize(Roles = new[] { "Student" })]
public class StudentController : Controller
{
    private readonly IApiService _apiService;

    public StudentController(IApiService apiService)
    {
        _apiService = apiService;
    }

    private void SetCommonViewData(string description = "Your courses and progress")
    {
        ViewData["Title"] = "My Learning";
        ViewData["ActiveMenu"] = "StudentHome";
        ViewData["PageDescription"] = description;
    }

    public async Task<IActionResult> Index()
    {
        SetCommonViewData();

        var vm = new StudentDashboardViewModel();

        var myEnrollments = await _apiService.GetAsync<List<EnrollmentDto>>("api/enrollments/my");
        if (myEnrollments.IsSuccess && myEnrollments.Data is not null)
        {
            vm.MyEnrollments = myEnrollments.Data;
        }
        else
        {
            TempData["ErrorMessage"] = myEnrollments.ErrorMessage ?? "Could not load your enrollments.";
        }

        var catalog = await _apiService.GetAsync<PagedResultViewModel<CourseDto>>("api/courses?isPublished=true&page=1&pageSize=24");
        if (catalog.IsSuccess && catalog.Data is not null)
        {
            vm.AvailableCourses = catalog.Data.Items;
        }

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enroll(Guid courseId)
    {
        var response = await _apiService.PostAsync<object>("api/enrollments", new { courseId });

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "You're enrolled! Track your progress below." : (response.ErrorMessage ?? "Could not enroll into this course.");

        return RedirectToAction(nameof(Index));
    }
}
