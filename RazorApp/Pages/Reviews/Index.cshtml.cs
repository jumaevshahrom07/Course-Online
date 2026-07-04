using System.Security.Claims;
using Application.DTOs.CourseDto;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorApp.Pages.Reviews;

public class Index(IReviewService reviewService, ICourseService courseService) : PageModel
{
    public List<ReviewRow> Reviews { get; set; } = new();

    public class ReviewRow
    {
        public Guid Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; } = "";
        public string StudentId { get; set; } = "";
        public string StudentName { get; set; } = "";
    }

    public async Task OnGetAsync()
    {
        // IReviewService.GetAllAsync требует courseId — глобального "GetAll" нет,
        // поэтому собираем отзывы по каждому курсу.
        var courseResult = await courseService.GetAllAsync(new CourseFilterDto { Page = 1, PageSize = 1000 });
        if (!courseResult.IsSuccess || courseResult.Data == null)
        {
            return;
        }

        foreach (var course in courseResult.Data.Items)
        {
            var reviewsResult = await reviewService.GetAllAsync(course.Id);
            if (!reviewsResult.IsSuccess || reviewsResult.Data == null)
            {
                continue;
            }

            foreach (var r in reviewsResult.Data)
            {
                Reviews.Add(new ReviewRow
                {
                    Id = r.Id,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt,
                    CourseId = r.CourseId,
                    CourseTitle = course.Title,
                    StudentId = r.StudentId,
                    StudentName = r.StudentName
                });
            }
        }

        Reviews = Reviews.OrderByDescending(r => r.CreatedAt).ToList();
    }

    // ───────────────── DELETE ─────────────────
    // This folder is restricted to AdminOnly (see Program.cs AuthorizeFolder), so the
    // ownership check inside ReviewService.DeleteAsync is always bypassed here anyway —
    // but we still pass the real logged-in user's id instead of a fake placeholder so the
    // audit trail / logs are accurate and behaviour stays correct if that changes later.
    public async Task<IActionResult> OnPostDeleteReviewAsync([FromForm] Guid id, [FromForm] Guid courseId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var result = await reviewService.DeleteAsync(courseId, id, userId: userId, role: "Admin");

        if (!result.IsSuccess)
        {
            return new JsonResult(new { success = false, error = result.Error ?? "Delete failed." });
        }

        return new JsonResult(new { success = true });
    }
}