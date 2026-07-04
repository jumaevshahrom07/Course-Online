using System.Security.Claims;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/feature-flags")]
[Authorize(Policy = "ManageFeatureFlags")]
public class FeatureFlagsController(IFeatureFlagService featureFlagService) : BaseController
{
    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    private string Role => User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await featureFlagService.GetAllAsync();
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    public class SetFlagRequest
    {
        public bool IsEnabled { get; set; }
        public string? Description { get; set; }
    }

    [HttpPut("{key}")]
    public async Task<IActionResult> Set(string key, [FromBody] SetFlagRequest request)
    {
        var result = await featureFlagService.SetAsync(key, request.IsEnabled, request.Description, UserId, Role);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }
}
