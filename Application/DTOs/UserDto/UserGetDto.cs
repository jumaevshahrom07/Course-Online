namespace Application.DTOs.UserDto;

public class UserGetDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? AvatarPath { get; set; }
    public List<string> Roles { get; set; } = null!;
    public bool ShowOnLeaderboard { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public bool EmailNotificationsEnabled { get; set; } = true;
    public bool InAppNotificationsEnabled { get; set; } = true;
    public string Language { get; set; } = "ru";
}