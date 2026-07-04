using System.Security.Claims;
using Application.DTOs.EnrollmentDto;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;


[ApiController]
[Route("api/enrollments")]
[Authorize]
public class EnrollmentsController(IEnrollmentService enrollmentService) : BaseController
{

    [HttpPost]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Enroll([FromBody] CreateEnrollmentDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var result = await enrollmentService.EnrollAsync(userId, dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin,Admin,Student")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await enrollmentService.CancelAsync(id, userId, role);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpPatch("{id}/status")]
    [Authorize(Policy = "ManageEnrollments")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateEnrollmentStatusDto dto)
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await enrollmentService.UpdateStatusAsync(id, role, dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpPatch("{id}/progress")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> UpdateProgress(Guid id, [FromBody] UpdateProgressDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var result = await enrollmentService.UpdateProgressAsync(id, userId, dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpGet("my")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetMyEnrollments()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var result = await enrollmentService.GetMyEnrollmentsAsync(userId);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpGet]
    [Authorize(Policy = "ManageEnrollments")]
    public async Task<IActionResult> GetAll([FromQuery] EnrollmentFilterDto filter)
    {
        var result = await enrollmentService.GetAllAsync(filter);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    // Instructor's free-text note about a student's progress on this enrollment.
    [HttpPatch("{id}/note")]
    [Authorize(Policy = "ManageCourses")]
    public async Task<IActionResult> UpdateNote(Guid id, [FromBody] UpdateInstructorNoteDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await enrollmentService.UpdateInstructorNoteAsync(id, userId, role, dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    // Roster (with notes + progress) of a single course — for the instructor's own course, or Admin.
    [HttpGet("course/{courseId}")]
    [Authorize(Policy = "ManageCourses")]
    public async Task<IActionResult> GetCourseRoster(Guid courseId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await enrollmentService.GetCourseRosterAsync(courseId, userId, role);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }
}