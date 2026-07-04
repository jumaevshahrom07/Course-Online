using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth;

public class VerifyCodeDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [Length(6, 6)]
    public string Code { get; set; } = "";
}