using System.Security.Claims;
using Application.DTOs.BroadcastDto;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/broadcasts")]
[Authorize]
public class BroadcastsController(IBroadcastService broadcastService) : BaseController
{
    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    private string Role => User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

    [HttpPost]
    [Authorize(Policy = "SendBroadcast")]
    public async Task<IActionResult> Send([FromBody] CreateBroadcastDto dto)
    {
        var result = await broadcastService.SendAsync(dto, UserId, Role);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyFeed([FromQuery] int count = 20)
    {
        var result = await broadcastService.GetMyFeedAsync(UserId, Role, count);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }
}
