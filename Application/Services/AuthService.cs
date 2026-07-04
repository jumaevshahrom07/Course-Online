using Application.Common;
using Application.DTOs.Auth;
using Application.DTOs.UserDto;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class AuthService(
    UserManager<User> userManager,
    IJwtTokenService tokenService,
    IEmailService emailService,
    IAuditLogService auditLogService,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<Result<string>> RegisterAsync(RegisterDto dto)
    {
        var existingUser = await userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
        {
            logger.LogWarning("User already exists");
            return Result<string>.Fail("User already exists", ErrorType.Validation);
        }

        var user = new User
        {
            UserName = dto.Email,
            FullName = dto.FullName,
            Email = dto.Email,
            // Self-registered Student/Instructor accounts are confirmed immediately.
            // Real SMTP delivery is unreliable in dev (lands in spam, gets blocked, etc.),
            // which previously locked people out after registering with no way in.
            // We still send the confirmation email below for completeness, but it is
            // no longer a precondition for logging in.
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            logger.LogWarning("Registration failed");
            return Result<string>.Fail(string.Join(", ", result.Errors
                .Select(x => x.Description)),
                ErrorType.Validation
            );
        }

        // Public self-registration may only grant Student or Instructor —
        // Admin accounts are never created through this endpoint.
        var requestedRole = dto.Role == UserRoles.Instructor
            ? UserRoles.Instructor
            : UserRoles.Student;

        var roleResult = await userManager.AddToRoleAsync(user, requestedRole);

        if (!roleResult.Succeeded)
        {
            logger.LogWarning("Failed to add role");
            return Result<string>.Fail(string.Join(", ", roleResult.Errors
            .Select(x => x.Description)), ErrorType.Validation);
        }

        //---------------------------------------------------------------------

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var confirmLink = $"http://localhost:5209/api/auth/confirm-email" +
                          $"?userId={user.Id}" +
                          $"&token={Uri.EscapeDataString(token)}";

        await emailService.SendEmailAsync(
            user.Email!,
            "Подтвердите email",
            $"<h2>Добро пожаловать!</h2>" +
            $"<p>Нажмите кнопку для подтверждения email:</p>" +
            $"<a href='{confirmLink}' style='background:#4CAF50;color:white;padding:10px 20px;text-decoration:none;border-radius:5px;'>Подтвердить email</a>"
        );

        // Logged for local/dev testing so you can confirm an account without
        // needing a real mailbox — open this URL in the browser.
        logger.LogInformation("Email confirmation link for {Email}: {Link}", user.Email, confirmLink);

        logger.LogInformation("Registered successfully.");
        return Result<string>.Ok("Registered successfully");
    }

    public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            logger.LogWarning("User not found");
            return Result<AuthResponseDto>.Fail("User not found", ErrorType.NotFound);
        }

        //----------------------------------------------------------------------------------
        if (!user.EmailConfirmed)
        {
            return Result<AuthResponseDto>.Fail("Email not confirmed", ErrorType.Validation);
        }

        // Enforce the Identity lockout policy configured in Program.cs: after too
        // many wrong passwords in a row, block further attempts for a while
        // instead of letting them be retried indefinitely.
        if (await userManager.IsLockedOutAsync(user))
        {
            logger.LogWarning("Account locked out due to repeated failed logins");
            return Result<AuthResponseDto>.Fail(
                "Account temporarily locked due to too many failed login attempts. Try again later.",
                ErrorType.Validation);
        }

        var result = await userManager.CheckPasswordAsync(user, dto.Password);
        if (!result)
        {
            await userManager.AccessFailedAsync(user);
            logger.LogWarning("Username or password is incorrect");
            return Result<AuthResponseDto>.Fail("Username or password is incorrect", ErrorType.Validation);
        }

        await userManager.ResetAccessFailedCountAsync(user);

        var role = await userManager.GetRolesAsync(user);
        var token = await tokenService.GenerateToken(user);

        var response = new AuthResponseDto
        {
            User = new UserGetDto
            {
                Id = user.Id,
                Email = user.Email!,
                FullName = user.FullName,
                AvatarPath = user.AvatarPath,
                Roles = role.ToList(),
                ShowOnLeaderboard = user.ShowOnLeaderboard
            },
            Token = token
        };
        logger.LogInformation("Logged in successfully");
        return Result<AuthResponseDto>.Ok(response);
    }

    public async Task<Result<string>> ChangePasswordAsync(string id, ChangePasswordDto dto)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null)
        {
            logger.LogWarning("User not found");
            return Result<string>.Fail("User not found", ErrorType.NotFound);
        }
        var result = await userManager.ChangePasswordAsync(user, dto.OldPassword, dto.NewPassword);
        if (!result.Succeeded)
        {
            logger.LogError("Failed to change password");
            return Result<string>.Fail(string.Join(", ", result.Errors
            .Select(x => x.Description)), ErrorType.Validation);
        }
        logger.LogInformation("Password changed successfully");
        return Result<string>.Ok("Password changed successfully");
    }

    public async Task<Result<string>> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            logger.LogWarning("User not found");
            return Result<string>.Fail("User not found", ErrorType.NotFound);
        }
        var code = new Random().Next(100000, 999999).ToString();
        user.ResetCode = code;
        user.ResetCodeExpirest = DateTime.UtcNow.AddMinutes(3);
        var updateResult = await userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            return Result<string>.Fail(string.Join(", ", updateResult.Errors
            .Select(x => x.Description)), ErrorType.Validation);
        }

        var sent = await emailService.SendEmailAsync(user.Email!, "Reset Code", $"Your code is: {code}");
        if (!sent)
        {
            logger.LogError("Failed to send email");
            return Result<string>.Fail("Failed to send email", ErrorType.Validation);
        }
        return Result<string>.Ok("Email sent successfully");
    }

    public async Task<Result<bool>> VerifyCodeAsync(VerifyCodeDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            logger.LogWarning("User not found");
            return Result<bool>.Fail("User not found", ErrorType.NotFound);
        }

        if (user.ResetCode == null ||
            user.ResetCodeExpirest == null ||
            user.ResetCode != dto.Code ||
            user.ResetCodeExpirest < DateTime.UtcNow)
        {
            logger.LogWarning("Invalid code");
            return Result<bool>.Fail("Invalid code", ErrorType.Validation);
        }

        return Result<bool>.Ok(true);
    }

    public async Task<Result<string>> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            logger.LogWarning("User not found");
            return Result<string>.Fail("User not found", ErrorType.NotFound);
        }

        if (user.ResetCode == null || user.ResetCodeExpirest == null)
        {
            logger.LogWarning("Reset code not found");
            return Result<string>.Fail("Reset code not found", ErrorType.Validation);
        }

        if (user.ResetCode != dto.Code)
        {
            logger.LogWarning("Invalid code");
            return Result<string>.Fail("Invalid code", ErrorType.Validation);
        }

        if (user.ResetCodeExpirest < DateTime.UtcNow)
        {
            logger.LogWarning("Code expired");
            return Result<string>.Fail("Code expired", ErrorType.Validation);
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, dto.Password);
        if (!result.Succeeded)
        {
            logger.LogWarning("Reset password failed");
            return Result<string>.Fail(string.Join(", ", result.Errors
            .Select(r => r.Description)), ErrorType.Validation);
        }

        user.ResetCode = null!;
        user.ResetCodeExpirest = null;

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            logger.LogInformation("Failed to update user");
            return Result<string>.Fail(string.Join(", ", updateResult.Errors
            .Select(u => u.Description)), ErrorType.Validation);
        }
        logger.LogInformation("Password reset successfully");
        return Result<string>.Ok("Password reset successfully");
    }

    //-------------------------------
    public async Task<Result<string>> ConfirmEmailAsync(string userId, string token)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result<string>.Fail("User not found", ErrorType.NotFound);
        }

        var result = await userManager.ConfirmEmailAsync(user, token);
        if (!result.Succeeded)
        {
            return Result<string>.Fail(string.Join(", ", result.Errors
                .Select(x => x.Description)), ErrorType.Validation);
        }
        return Result<string>.Ok("Email confirmed successfully");
    }

    public async Task<Result<string>> SendPhoneConfirmCodeAsync(string userId, string phoneNumber)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result<string>.Fail("User not found", ErrorType.NotFound);
        }

        var code = new Random().Next(100000, 999999).ToString();
        user.PhoneNumber = phoneNumber;
        user.PhoneConfirmCode = code;
        user.PhoneConfirmCodeExpires = DateTime.UtcNow.AddMinutes(3);

        await userManager.UpdateAsync(user);
        logger.LogInformation("Phone confirm code: {code}", code);
        return Result<string>.Ok("Code sent");
    }

    public async Task<Result<string>> ConfirmPhoneAsync(string userId, string code)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result<string>.Fail("User not found", ErrorType.NotFound);
        }

        if (user.PhoneConfirmCode == null ||
            user.PhoneConfirmCodeExpires == null ||
            user.PhoneConfirmCode != code ||
            user.PhoneConfirmCodeExpires < DateTime.UtcNow)
        {
            return Result<string>.Fail("Invalid or expired code", ErrorType.Validation);
        }

        user.PhoneNumberConfirmed = true;
        user.PhoneConfirmCode = null;
        user.PhoneConfirmCodeExpires = null;

        await userManager.UpdateAsync(user);
        return Result<string>.Ok("Phone confirmed successfully");
    }

    public async Task<Result<bool>> SetLeaderboardVisibilityAsync(string userId, bool showOnLeaderboard)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result<bool>.Fail("User not found", ErrorType.NotFound);
        }

        user.ShowOnLeaderboard = showOnLeaderboard;
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            logger.LogWarning("Failed to update leaderboard visibility");
            return Result<bool>.Fail("Failed to update preference", ErrorType.Validation);
        }

        return Result<bool>.Ok(showOnLeaderboard);
    }

    public async Task<Result<AuthResponseDto>> ImpersonateAsync(string targetUserId, string actingUserId, string actingUserRole)
    {
        var target = await userManager.FindByIdAsync(targetUserId);
        if (target is null)
        {
            return Result<AuthResponseDto>.Fail("User not found", ErrorType.NotFound);
        }

        var targetRoles = await userManager.GetRolesAsync(target);

        // Never allow impersonating another SuperAdmin — same "SuperAdmin
        // accounts are read-only through the API" rule as UserService.
        if (targetRoles.Contains(UserRoles.SuperAdmin))
        {
            logger.LogWarning("Attempted to impersonate a SuperAdmin account");
            return Result<AuthResponseDto>.Fail("Cannot impersonate a SuperAdmin account", ErrorType.Forbidden);
        }

        var token = await tokenService.GenerateToken(target, impersonatedByUserId: actingUserId);

        var actor = await userManager.FindByIdAsync(actingUserId);
        await auditLogService.LogAsync(
            actorUserId: actingUserId,
            actorName: actor?.FullName ?? actingUserRole,
            actorRole: actingUserRole,
            action: "Impersonate",
            entityType: "User",
            entityId: target.Id,
            description: $"{actingUserRole} {actor?.FullName ?? actingUserId} impersonated {(targetRoles.FirstOrDefault() ?? "user")} {target.Email}");

        return Result<AuthResponseDto>.Ok(new AuthResponseDto
        {
            Token = token,
            User = new UserGetDto
            {
                Id = target.Id,
                Email = target.Email!,
                FullName = target.FullName,
                Roles = targetRoles.ToList(),
                ShowOnLeaderboard = target.ShowOnLeaderboard
            }
        });
    }

    public async Task<Result<UserGetDto>> GetMeAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result<UserGetDto>.Fail("User not found", ErrorType.NotFound);
        }

        var roles = await userManager.GetRolesAsync(user);
        return Result<UserGetDto>.Ok(new UserGetDto
        {
            Id = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            AvatarPath = user.AvatarPath,
            PhoneNumber = user.PhoneNumber,
            Roles = roles.ToList(),
            ShowOnLeaderboard = user.ShowOnLeaderboard,
            CreatedAt = user.CreatedAt,
            EmailNotificationsEnabled = user.EmailNotificationsEnabled,
            InAppNotificationsEnabled = user.InAppNotificationsEnabled,
            Language = user.Language
        });
    }

    public async Task<Result<UserGetDto>> UpdateMyProfileAsync(string userId, string fullName, string? phoneNumber)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result<UserGetDto>.Fail("User not found", ErrorType.NotFound);
        }

        user.FullName = fullName;
        user.PhoneNumber = phoneNumber;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return Result<UserGetDto>.Fail("Failed to update profile", ErrorType.Validation);
        }

        var roles = await userManager.GetRolesAsync(user);
        return Result<UserGetDto>.Ok(new UserGetDto
        {
            Id = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            AvatarPath = user.AvatarPath,
            Roles = roles.ToList(),
            ShowOnLeaderboard = user.ShowOnLeaderboard,
            CreatedAt = user.CreatedAt,
            EmailNotificationsEnabled = user.EmailNotificationsEnabled,
            InAppNotificationsEnabled = user.InAppNotificationsEnabled,
            Language = user.Language
        });
    }

    public async Task<Result<UserGetDto>> UpdateMyPreferencesAsync(string userId, bool emailNotifications, bool inAppNotifications, string language)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result<UserGetDto>.Fail("User not found", ErrorType.NotFound);
        }

        user.EmailNotificationsEnabled = emailNotifications;
        user.InAppNotificationsEnabled = inAppNotifications;
        user.Language = string.IsNullOrWhiteSpace(language) ? "ru" : language;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return Result<UserGetDto>.Fail("Failed to update preferences", ErrorType.Validation);
        }

        var roles = await userManager.GetRolesAsync(user);
        return Result<UserGetDto>.Ok(new UserGetDto
        {
            Id = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            AvatarPath = user.AvatarPath,
            Roles = roles.ToList(),
            ShowOnLeaderboard = user.ShowOnLeaderboard,
            CreatedAt = user.CreatedAt,
            EmailNotificationsEnabled = user.EmailNotificationsEnabled,
            InAppNotificationsEnabled = user.InAppNotificationsEnabled,
            Language = user.Language
        });
    }

    public async Task<Result<string>> DeleteMyAccountAsync(string userId, string currentPassword)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result<string>.Fail("User not found", ErrorType.NotFound);
        }

        var roles = await userManager.GetRolesAsync(user);
        if (roles.Contains(UserRoles.SuperAdmin))
        {
            logger.LogWarning("Attempted self-deletion of a SuperAdmin account");
            return Result<string>.Fail("SuperAdmin accounts cannot be deleted through the API", ErrorType.Forbidden);
        }

        var passwordValid = await userManager.CheckPasswordAsync(user, currentPassword);
        if (!passwordValid)
        {
            return Result<string>.Fail("Incorrect password", ErrorType.Validation);
        }

        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            return Result<string>.Fail("Failed to delete account", ErrorType.Internal);
        }

        await auditLogService.LogAsync(
            actorUserId: userId,
            actorName: user.FullName,
            actorRole: roles.FirstOrDefault() ?? "Unknown",
            action: "SelfAccountDeleted",
            entityType: "User",
            entityId: userId,
            description: $"{user.FullName} ({user.Email}) deleted their own account");

        return Result<string>.Ok("Account deleted");
    }
}