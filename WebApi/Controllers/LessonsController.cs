using System.Security.Claims;
using Application.DTOs.LessonDto;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/courses/{courseId}/lessons")]
[Authorize]
public class LessonsController(ILessonService lessonService) : BaseController
{

    [HttpGet]
    public async Task<IActionResult> GetAll(Guid courseId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await lessonService.GetAllAsync(courseId, userId, role);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid courseId, Guid id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await lessonService.GetByIdAsync(courseId, id, userId, role);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize(Policy = "ManageLessons")]
    public async Task<IActionResult> Create(Guid courseId, [FromBody] CreateLessonDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await lessonService.CreateAsync(courseId, userId, role, dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "ManageLessons")]
    public async Task<IActionResult> Update(Guid courseId, Guid id, [FromBody] UpdateLessonDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await lessonService.UpdateAsync(courseId, id, userId, role, dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "ManageLessons")]
    public async Task<IActionResult> Delete(Guid courseId, Guid id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await lessonService.DeleteAsync(courseId, id, userId, role);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    // Called by the video player on the lesson page as the student watches —
    // periodically while playing, and once more when the video ends.
    [HttpPost("{id}/progress")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> MarkProgress(Guid courseId, Guid id, [FromBody] MarkLessonProgressDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await lessonService.MarkProgressAsync(courseId, id, userId, role, dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }
}