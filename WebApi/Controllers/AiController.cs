using System.Security.Claims;
using Application.DTOs.Ai;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>
/// One endpoint, three personalities — the system prompt sent to Claude changes based
/// on the caller's role (taken from their JWT, not the request body, so it cannot be
/// spoofed by the client).
/// </summary>
[ApiController]
[Route("api/ai")]
[Authorize]
public class AiController(IAiAssistantService aiAssistantService) : BaseController
{
    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] AiChatRequestDto dto)
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "Student";
        var fullName = User.FindFirst("FullName")?.Value
                        ?? User.Identity?.Name
                        ?? "there";

        var result = await aiAssistantService.AskAsync(role, fullName, dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }
}
