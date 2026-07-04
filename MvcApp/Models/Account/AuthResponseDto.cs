namespace MvcApp.Models.Account;

/// <summary>Mirrors Application.DTOs.Auth.AuthResponseDto</summary>
public class AuthResponseDto
{
    public UserGetDto User { get; set; } = new();
    public string Token { get; set; } = string.Empty;
}

/// <summary>Mirrors Application.DTOs.UserDto.UserGetDto</summary>
public class UserGetDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? AvatarPath { get; set; }
    public List<string> Roles { get; set; } = new();
    public bool ShowOnLeaderboard { get; set; } = true;
    public bool EmailNotificationsEnabled { get; set; } = true;
    public bool InAppNotificationsEnabled { get; set; } = true;
    public string Language { get; set; } = "ru";
}
