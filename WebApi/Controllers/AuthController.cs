using Application.DTOs.Auth;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace WebApi.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting("AuthPolicy")]
public class AuthController(IAuthService authService) : BaseController
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await authService.RegisterAsync(dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await authService.LoginAsync(dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null) return Unauthorized("User not found in token");

        var result = await authService.GetMeAsync(userId);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    public class UpdateProfileRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
    }

    [Authorize]
    [HttpPut("me/profile")]
    public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateProfileRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null) return Unauthorized("User not found in token");

        var result = await authService.UpdateMyProfileAsync(userId, request.FullName, request.PhoneNumber);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    public class UpdatePreferencesRequest
    {
        public bool EmailNotificationsEnabled { get; set; } = true;
        public bool InAppNotificationsEnabled { get; set; } = true;
        public string Language { get; set; } = "ru";
    }

    [Authorize]
    [HttpPut("me/preferences")]
    public async Task<IActionResult> UpdateMyPreferences([FromBody] UpdatePreferencesRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null) return Unauthorized("User not found in token");

        var result = await authService.UpdateMyPreferencesAsync(
            userId, request.EmailNotificationsEnabled, request.InAppNotificationsEnabled, request.Language);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [Authorize]
    [HttpDelete("me")]
    public async Task<IActionResult> DeleteMyAccount([FromQuery] string password)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null) return Unauthorized("User not found in token");

        var result = await authService.DeleteMyAccountAsync(userId, password);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null) return Unauthorized("User not found in token");

        var result = await authService.ChangePasswordAsync(userId, dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    // Design spec 2.5: "показывать меня в топ-студентах" toggle — self-service,
    // any authenticated user (in practice only meaningful for Student).
    [Authorize]
    [HttpPatch("leaderboard-visibility")]
    public async Task<IActionResult> SetLeaderboardVisibility([FromQuery] bool show)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null) return Unauthorized("User not found in token");

        var result = await authService.SetLeaderboardVisibilityAsync(userId, show);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [Authorize(Policy = "Impersonate")]
    [HttpPost("impersonate/{targetUserId}")]
    public async Task<IActionResult> Impersonate(string targetUserId)
    {
        var actingUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var actingUserRole = User.FindFirst(ClaimTypes.Role)?.Value;
        if (actingUserId is null || actingUserRole is null) return Unauthorized("User not found in token");

        var result = await authService.ImpersonateAsync(targetUserId, actingUserId, actingUserRole);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        var result = await authService.ForgotPasswordAsync(dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpPost("verify-code")]
    public async Task<IActionResult> VerifyCode([FromBody] VerifyCodeDto dto)
    {
        var result = await authService.VerifyCodeAsync(dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        var result = await authService.ResetPasswordAsync(dto);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpGet("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromQuery] string userId, [FromQuery] string token)
    {
        var result = await authService.ConfirmEmailAsync(userId, token);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [Authorize]
    [HttpPost("send-phone-code")]
    public async Task<IActionResult> SendPhoneCode([FromBody] SendPhoneCodeDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var result = await authService.SendPhoneConfirmCodeAsync(userId, dto.PhoneNumber);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [Authorize]
    [HttpPost("confirm-phone")]
    public async Task<IActionResult> ConfirmPhone([FromBody] ConfirmPhoneDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var result = await authService.ConfirmPhoneAsync(userId, dto.Code);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }
}