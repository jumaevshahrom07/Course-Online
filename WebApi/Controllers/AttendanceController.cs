using System.Security.Claims;
using Application.DTOs.AttendanceDto;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/courses/{courseId}/attendance")]
[Authorize]
public class AttendanceController(IAttendanceService attendanceService) : BaseController
{
    // Instructor/Admin marks attendance for the whole class for one lesson/session.
    [HttpPost("lessons/{lessonId}")]
    [Authorize(Policy = "MarkAttendance")]
    public async Task<IActionResult> MarkBulk(Guid courseId, Guid lessonId, [FromBody] MarkAttendanceBulkDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await attendanceService.MarkBulkAsync(courseId, lessonId, userId, role, dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    // Attendance list for a single lesson/session — instructor/admin only.
    [HttpGet("lessons/{lessonId}")]
    [Authorize(Policy = "MarkAttendance")]
    public async Task<IActionResult> GetByLesson(Guid courseId, Guid lessonId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await attendanceService.GetByLessonAsync(courseId, lessonId, userId, role);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    // A student's own attendance summary for this course.
    [HttpGet("my")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetMyAttendance(Guid courseId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var result = await attendanceService.GetMyAttendanceAsync(courseId, userId);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    // Full per-student attendance report for the course — instructor/admin.
    [HttpGet("report")]
    [Authorize(Policy = "MarkAttendance")]
    public async Task<IActionResult> GetCourseReport(Guid courseId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await attendanceService.GetCourseReportAsync(courseId, userId, role);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }
}
