using System.ComponentModel.DataAnnotations;

namespace BlazorApp.Models;

public class LoginModel
{
    [Required(ErrorMessage = "Введите email"), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите пароль")]
    public string Password { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public UserGetDto User { get; set; } = new();
    public string Token { get; set; } = string.Empty;
}

public class UserGetDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? AvatarPath { get; set; }
    public List<string> Roles { get; set; } = new();
}
