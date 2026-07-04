using System.Security.Claims;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

// Cross-course attendance reports. Separate from AttendanceController because
// these aren't scoped to a single course: Instructor sees risk students across
// all of their own courses, Admin sees it across the whole platform.
[ApiController]
[Route("api/attendance")]
[Authorize(Policy = "MarkAttendance")]
public class AttendanceReportsController(IAttendanceService attendanceService) : BaseController
{
    // Students with low attendance and/or 2+ absences in a row — the
    // "at risk of dropping out" report requested for the Admin/Instructor dashboards.
    [HttpGet("at-risk")]
    public async Task<IActionResult> GetAtRiskStudents()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await attendanceService.GetAtRiskStudentsAsync(userId, role);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }
}
