using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Domain.Entities;

public class User : IdentityUser
{
    // Kept in sync with the actually-enforced rule in RegisterDto/UserCreateDto
    // (MinLength(3)) — those DTO attributes are what really gets validated on
    // registration; this entity-level annotation was previously out of sync (MinLength(8)).
    [Required, MinLength(3), MaxLength(40)]
    public string FullName { get; set; } = string.Empty;
    public string? ResetCode { get; set; } = string.Empty;
    public DateTime? ResetCodeExpirest { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? PhoneConfirmCode { get; set; }
    public DateTime? PhoneConfirmCodeExpires { get; set; }
    public string? AvatarPath { get; set; }

    // Design spec 2.5: "показывать меня в топ-студентах" — defaults to true
    // (opt-out, not opt-in) since that's what makes the leaderboard feature
    // useful by default, but a Student can turn it off from Settings.
    public bool ShowOnLeaderboard { get; set; } = true;

    // Settings page "Notifications" section — was purely localStorage before
    // (lost on a different browser/device), now a real per-account preference.
    public bool EmailNotificationsEnabled { get; set; } = true;
    public bool InAppNotificationsEnabled { get; set; } = true;

    // Settings page "Appearance → Language" — same reasoning, was
    // localStorage-only before.
    [MaxLength(5)]
    public string Language { get; set; } = "ru";
}