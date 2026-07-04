using Microsoft.AspNetCore.Mvc;
using MvcApp.Filters;
using MvcApp.Models.Ai;
using MvcApp.Services;

namespace MvcApp.Controllers;

/// <summary>
/// Thin proxy: the browser never talks to the backend Web API (or Grok) directly —
/// it calls this controller, which forwards to POST api/ai/chat with the session's JWT
/// attached. The backend decides which "personality" to use based on the JWT role claim.
/// </summary>
[JwtSessionAuthorize(Roles = new[] { "SuperAdmin", "Admin", "Instructor", "Student" })]
public class AiController : Controller
{
    private readonly IApiService _apiService;

    public AiController(IApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpPost]
    public async Task<IActionResult> Chat([FromBody] AiChatRequestViewModel model)
    {
        if (model is null || string.IsNullOrWhiteSpace(model.Message))
        {
            return BadRequest(new { error = "Message cannot be empty." });
        }

        var response = await _apiService.PostAsync<AiChatResponseViewModel>("api/ai/chat", new
        {
            message = model.Message,
            history = model.History.Select(h => new { role = h.Role, content = h.Content })
        });

        if (!response.IsSuccess || response.Data is null)
        {
            return StatusCode(response.StatusCode == 0 ? 502 : response.StatusCode,
                new { error = response.ErrorMessage ?? "AI assistant is unavailable right now." });
        }

        return Json(new { reply = response.Data.Reply });
    }
}
