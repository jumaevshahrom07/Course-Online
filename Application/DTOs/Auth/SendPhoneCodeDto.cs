using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth;

public class SendPhoneCodeDto
{
    [Required, RegularExpression(@"^[\d\s\+\-\(\)]{7,20}$", ErrorMessage = "Invalid phone number")]
    public string PhoneNumber { get; set; } = string.Empty;
}