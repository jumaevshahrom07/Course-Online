using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth;

public class ConfirmPhoneDto
{
    [Required]
    public string Code { get; set; } = string.Empty;
}