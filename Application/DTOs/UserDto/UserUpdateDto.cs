using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.UserDto;

public class UserUpdateDto
{
    // Matches Domain.Entities.User.FullName's DB column width (varchar(40)).
    [Required, MinLength(3), MaxLength(40)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(3)]
    public string Role { get; set; } = string.Empty;

    [RegularExpression(@"^[\d\s\+\-\(\)]{7,20}$", ErrorMessage = "Invalid phone number")]
    public string? PhoneNumber { get; set; }
}