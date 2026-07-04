using System.Security.Claims;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

// Cross-course schedule views — not scoped to one course, same reasoning as
// AttendanceReportsController/MySubmissionsController. Role-scoped inside the
// service: Instructor sees own courses, SuperAdmin/Admin see the platform,
// Student sees their enrolled courses.
[ApiController]
[Route("api/my-schedule")]
[Authorize]
public class MyScheduleController(IScheduleService scheduleService) : BaseController
{
    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    private string Role => User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

    // Weekly grid widget (design spec 3.4 "Instructor Hub" top element).
    [HttpGet("grid")]
    public async Task<IActionResult> GetWeeklyGrid()
    {
        var result = await scheduleService.GetWeeklyGridAsync(UserId, Role);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    // Countdown widget (Student "Ближайшее занятие") / "Сегодня" widget (Instructor).
    [HttpGet("next")]
    public async Task<IActionResult> GetNextSession()
    {
        var result = await scheduleService.GetNextSessionAsync(UserId, Role);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }
}
