using System.ComponentModel.DataAnnotations;

namespace MvcApp.Models.Settings;

/// <summary>Read-only profile summary shown at the top of the Settings page.</summary>
public class ProfileSummaryViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public bool ShowOnLeaderboard { get; set; } = true;
    public bool EmailNotificationsEnabled { get; set; } = true;
    public bool InAppNotificationsEnabled { get; set; } = true;
    public string Language { get; set; } = "ru";
}

public class EditProfileViewModel
{
    [Required(ErrorMessage = "Full name is required"), MinLength(3), MaxLength(40)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [RegularExpression(@"^[\d\s\+\-\(\)]{7,20}$", ErrorMessage = "Неверный формат номера телефона")]
    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }
}

public class PreferencesViewModel
{
    public bool EmailNotificationsEnabled { get; set; } = true;
    public bool InAppNotificationsEnabled { get; set; } = true;
    public string Language { get; set; } = "ru";
}

public class DeleteAccountViewModel
{
    [Required(ErrorMessage = "Enter your password to confirm")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Current password is required")]
    [DataType(DataType.Password)]
    [Display(Name = "Current Password")]
    public string OldPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    [DataType(DataType.Password)]
    [Display(Name = "New Password")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your new password")]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm New Password")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

/// <summary>Everything rendered on the Settings page, for every role.</summary>
public class SettingsViewModel
{
    public ProfileSummaryViewModel Profile { get; set; } = new();
    public ChangePasswordViewModel PasswordForm { get; set; } = new();
    public EditProfileViewModel ProfileForm { get; set; } = new();
    public PreferencesViewModel PreferencesForm { get; set; } = new();
    public DeleteAccountViewModel DeleteForm { get; set; } = new();
}
