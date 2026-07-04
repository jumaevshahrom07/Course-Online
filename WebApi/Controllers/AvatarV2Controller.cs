using Application.Interfaces;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace WebApi.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/avatars")]
[ApiVersion(2)]
[Authorize]
public class AvatarV2Controller(IAvatarService avatarService) : BaseController
{
    [HttpPost("upload")]
    public async Task<IActionResult> UploadAvatar(IFormFile file)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
            return Unauthorized();

        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var result = await avatarService.UploadAvatarAsync(userId, file, baseUrl);
        if (!result.IsSuccess)
            return HandleError(result);

        return Ok(new
        {
            result.Data,
            Version = "v2",
            UploadedAt = DateTime.UtcNow
        });
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAvatar()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
            return Unauthorized();

        var result = await avatarService.DeleteAvatarAsync(userId);
        if (!result.IsSuccess)
            return HandleError(result);

        return Ok(new
        {
            Message = result.Data,
            DeletedAt = DateTime.UtcNow
        });
    }
}