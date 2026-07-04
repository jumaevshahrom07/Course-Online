using System.Security.Claims;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/lessons/{lessonId}/video")]
[Authorize(Policy = "ManageLessons")]
public class LessonVideoController(IVideoUploadService videoUploadService) : BaseController
{
    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    private string Role => User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

    // Default Kestrel/IIS request body limits (~28-30MB) would reject
    // anything but tiny clips — this raises the limit for just this one
    // action instead of globally, since only video uploads need it. Kept in
    // sync with VideoUploadService.MaxFileSize; the service check is what
    // actually enforces it, this just lets the request reach that check.
    [HttpPost("upload")]
    [RequestSizeLimit(500L * 1024 * 1024)]
    public async Task<IActionResult> Upload(Guid lessonId, IFormFile file)
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var result = await videoUploadService.UploadLessonVideoAsync(lessonId, file, UserId, Role, baseUrl);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(Guid lessonId)
    {
        var result = await videoUploadService.DeleteLessonVideoAsync(lessonId, UserId, Role);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }
}
