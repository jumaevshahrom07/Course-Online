using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.UserDto;

public class UserCreateDto
{
    // Matches Domain.Entities.User.FullName's DB column width (varchar(40)).
    [Required, MinLength(3), MaxLength(40)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;

    [RegularExpression(@"^[\d\s\+\-\(\)]{7,20}$", ErrorMessage = "Invalid phone number")]
    public string? PhoneNumber { get; set; }
}