using Microsoft.AspNetCore.Mvc;
using MvcApp.Filters;
using MvcApp.Models.Dashboard;
using MvcApp.Services;

namespace MvcApp.Controllers;

[JwtSessionAuthorize]
public class DashboardController : Controller
{
    private readonly IApiService _apiService;

    public DashboardController(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Dashboard";
        ViewData["ActiveMenu"] = "Dashboard";
        ViewData["PageDescription"] = "Overview of the Online Course Platform";

        var vm = new DashboardViewModel();

        var summaryResponse = await _apiService.GetAsync<DashboardSummaryDto>("api/dashboard/summary");
        if (summaryResponse.IsSuccess && summaryResponse.Data is not null)
        {
            vm.Summary = summaryResponse.Data;
        }
        else
        {
            TempData["ErrorMessage"] = summaryResponse.ErrorMessage ?? "Не удалось загрузить статистику дашборда.";
        }

        var topCoursesResponse = await _apiService.GetAsync<List<TopCourseDto>>("api/dashboard/top-courses");
        if (topCoursesResponse.IsSuccess && topCoursesResponse.Data is not null)
        {
            vm.TopCourses = topCoursesResponse.Data;
        }

        var revenueResponse = await _apiService.GetAsync<List<CategoryRevenueDto>>("api/dashboard/revenue-by-category");
        if (revenueResponse.IsSuccess && revenueResponse.Data is not null)
        {
            vm.RevenueByCategory = revenueResponse.Data;
        }

        return View(vm);
    }
}
