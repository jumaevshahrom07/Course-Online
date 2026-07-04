using System.Security.Claims;
using Application.DTOs.ReviewDto;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/courses/{courseId}/reviews")]
public class ReviewsController(IReviewService reviewService) : BaseController
{

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(Guid courseId)
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        var result = await reviewService.GetAllAsync(courseId, role);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpPut("{id}/moderate")]
    [Authorize(Policy = "ModerateReviews")]
    public async Task<IActionResult> Moderate(Guid courseId, Guid id, [FromBody] ModerateReviewDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

        var result = await reviewService.ModerateAsync(id, dto, userId, role);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Create(Guid courseId, [FromBody] CreateReviewDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var result = await reviewService.CreateAsync(courseId, userId, dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Update(Guid courseId, Guid id, [FromBody] UpdateReviewDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var result = await reviewService.UpdateAsync(courseId, id, userId, dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin,Admin,Student")]
    public async Task<IActionResult> Delete(Guid courseId, Guid id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var result = await reviewService.DeleteAsync(courseId, id, userId, role);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }
}