using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

// Cross-course flagged-reviews queue — not scoped to one course, same
// reasoning as AttendanceReportsController/MySubmissionsController.
[ApiController]
[Route("api/moderation-queue")]
[Authorize(Policy = "ModerateReviews")]
public class ModerationQueueController(IReviewService reviewService) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetQueue()
    {
        var result = await reviewService.GetModerationQueueAsync();
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }
}
