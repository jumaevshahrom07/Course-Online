using Application.Common;
using Application.DTOs.Auth;
using Application.DTOs.UserDto;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<Result<string>> RegisterAsync(RegisterDto dto);
    Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto);
    Task<Result<string>> ChangePasswordAsync(string id, ChangePasswordDto dto);
    Task<Result<string>> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<Result<bool>> VerifyCodeAsync(VerifyCodeDto dto);
    Task<Result<string>> ResetPasswordAsync(ResetPasswordDto dto);

    //----------------------------------------------------------------
    Task<Result<string>> ConfirmEmailAsync(string userId, string token);
    Task<Result<string>> SendPhoneConfirmCodeAsync(string userId, string phoneNumber);
    Task<Result<string>> ConfirmPhoneAsync(string userId, string code);

    // Design spec 2.5: "показывать меня в топ-студентах" — self-service, no
    // admin approval needed, lives here (not UserService) since it's the
    // account owner changing their own preference, not an admin managing users.
    Task<Result<bool>> SetLeaderboardVisibilityAsync(string userId, bool showOnLeaderboard);

    // Design spec 2.1: SuperAdmin support tool — issues a token for another
    // user's identity, always logged. actingUserId/actingUserRole identify
    // the SuperAdmin doing the impersonating (for the audit entry).
    // Design spec — lets any frontend re-fetch the caller's own current
    // profile (avatar, ShowOnLeaderboard, roles) straight from the DB,
    // instead of trusting a possibly-stale snapshot cached in MVC Session
    // from whenever they last logged in.
    Task<Result<UserGetDto>> GetMeAsync(string userId);

    // Self-service profile edit — FullName/Phone only, no password needed.
    // Deliberately separate from UserService.UpdateAsync (which is the
    // Admin-tier "manage anyone" path with its own role-hierarchy rules):
    // this is the account owner editing their own basic info.
    Task<Result<UserGetDto>> UpdateMyProfileAsync(string userId, string fullName, string? phoneNumber);

    // Notification/language preferences — self-service, no password needed.
    Task<Result<UserGetDto>> UpdateMyPreferencesAsync(string userId, bool emailNotifications, bool inAppNotifications, string language);

    // Self-service account deletion — requires the current password as
    // confirmation (same bar as ChangePasswordAsync) since this is
    // irreversible. SuperAdmin accounts can't self-delete through here —
    // same "SuperAdmin is read-only via the API" rule as everywhere else.
    Task<Result<string>> DeleteMyAccountAsync(string userId, string currentPassword);

    Task<Result<AuthResponseDto>> ImpersonateAsync(string targetUserId, string actingUserId, string actingUserRole);
}