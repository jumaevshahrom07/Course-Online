using System.ComponentModel.DataAnnotations;

namespace MvcApp.Models.Account;

public class VerifyCodeViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Verification code is required")]
    [StringLength(6, MinimumLength = 4, ErrorMessage = "Code must be 4–6 characters")]
    [Display(Name = "Verification Code")]
    public string Code { get; set; } = string.Empty;
}
