using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth;

public class RegisterDto
{
    // MaxLength added — was previously missing entirely, so a name longer than the
    // DB column width (varchar(40) on Domain.Entities.User.FullName) would pass
    // validation here and then throw at SaveChanges.
    [Required]
    [MinLength(3)]
    [MaxLength(40)]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = "";

    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = "";

    /// <summary>
    /// Self-service role. Only "Student" or "Instructor" are accepted here —
    /// Admin accounts can only be created from inside the Admin Panel.
    /// </summary>
    public string Role { get; set; } = "Student";
}
