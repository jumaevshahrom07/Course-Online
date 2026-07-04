using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MvcApp.Filters;
using MvcApp.Models.Common;
using MvcApp.Models.Course;
using MvcApp.Models.Review;
using MvcApp.Services;

namespace MvcApp.Controllers;

[JwtSessionAuthorize]
public class ReviewsController : Controller
{
    private readonly IApiService _apiService;

    public ReviewsController(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index(Guid? courseId, int? rating)
    {
        ViewData["Title"] = "Reviews";
        ViewData["ActiveMenu"] = "Reviews";
        ViewData["PageDescription"] = "Moderate student reviews across all courses";

        var coursesResponse = await _apiService.GetAsync<PagedResultViewModel<CourseDto>>("api/courses?page=1&pageSize=500");
        var courses = coursesResponse.Data?.Items ?? new List<CourseDto>();

        var reviews = new List<ReviewDto>();
        var coursesToScan = courseId.HasValue
            ? courses.Where(c => c.Id == courseId.Value).ToList()
            : courses;

        foreach (var course in coursesToScan)
        {
            var response = await _apiService.GetAsync<List<ReviewDto>>($"api/courses/{course.Id}/reviews");
            if (response.IsSuccess && response.Data is not null)
            {
                foreach (var review in response.Data)
                {
                    review.CourseTitle = course.Title;
                    reviews.Add(review);
                }
            }
        }

        if (rating.HasValue)
        {
            reviews = reviews.Where(r => r.Rating == rating.Value).ToList();
        }

        reviews = reviews.OrderByDescending(r => r.CreatedAt).ToList();

        ViewBag.Courses = new SelectList(courses, "Id", "Title", courseId);
        ViewBag.Ratings = new SelectList(Enumerable.Range(1, 5).Reverse(), rating);
        ViewBag.CourseId = courseId;
        ViewBag.Rating = rating;

        return View(reviews);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, Guid courseId)
    {
        var response = await _apiService.DeleteAsync<object>($"api/courses/{courseId}/reviews/{id}");

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Отзыв успешно удалён." : (response.ErrorMessage ?? "Не удалось удалить отзыв.");

        return RedirectToAction(nameof(Index));
    }
}
