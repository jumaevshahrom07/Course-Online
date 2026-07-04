using System.Security.Claims;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/leaderboard")]
[Authorize]
public class LeaderboardController(ILeaderboardService leaderboardService) : BaseController
{
    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    private string Role => User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

    // Platform-wide ranking — SuperAdmin/Admin management view.
    [HttpGet("platform")]
    [Authorize(Policy = "ViewSettings")]
    public async Task<IActionResult> GetPlatform()
    {
        var result = await leaderboardService.GetPlatformLeaderboardAsync(Role);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    // One course's ranking. Instructor/Admin/SuperAdmin get the unfiltered
    // view; a Student caller is routed to the privacy-filtered version.
    [HttpGet("course/{courseId}")]
    public async Task<IActionResult> GetCourseLeaderboard(Guid courseId)
    {
        var result = Role == "Student"
            ? await leaderboardService.GetCourseLeaderboardForStudentAsync(courseId, UserId)
            : await leaderboardService.GetCourseLeaderboardAsync(courseId, UserId, Role);

        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    // Compact "Вы #7 из 42" widget — Student only, always shows own position
    // regardless of their own privacy opt-out.
    [HttpGet("course/{courseId}/my-position")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetMyPosition(Guid courseId)
    {
        var result = await leaderboardService.GetMyPositionAsync(courseId, UserId);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }
}
