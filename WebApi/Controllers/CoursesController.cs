using System.Security.Claims;
using Application.DTOs.CourseDto;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController(ICourseService courseService) : BaseController
{

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] CourseFilterDto filter)
    {
        var result = await courseService.GetAllAsync(filter);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await courseService.GetByIdAsync(id);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize(Policy = "ManageCourses")]
    public async Task<IActionResult> Create([FromBody] CreateCourseDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var result = await courseService.CreateAsync(userId, dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "ManageCourses")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCourseDto
     dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await courseService.UpdateAsync(id, userId, role, dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "ManageCourses")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await courseService.DeleteAsync(id, userId, role);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpPatch("{id}/publish")]
    [Authorize(Policy = "ManageCourses")]
    public async Task<IActionResult> Publish(Guid id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await courseService.PublishAsync(id, userId, role);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpPost("{id}/thumbnail")]
    [Authorize(Policy = "ManageCourses")]
    public async Task<IActionResult> UploadThumbnail(Guid id, IFormFile file)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var result = await courseService.UploadThumbnailAsync(id, userId, role, file, baseUrl);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }
}