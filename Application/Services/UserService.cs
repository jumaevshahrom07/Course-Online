using Application.Common;
using Application.DTOs.UserDto;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class UserService(
    UserManager<User> userManager,
    RoleManager<IdentityRole> roleManager,
    IAuditLogService auditLogService,
    ILogger<UserService> logger) : IUserService
{
    public async Task<Result<List<UserGetDto>>> GetAllAsync()
    {
        var users = userManager.Users.ToList();
        var result = new List<UserGetDto>();

        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            result.Add(new UserGetDto
            {
                Id = user.Id,
                Email = user.Email!,
                FullName = user.FullName!,
                PhoneNumber = user.PhoneNumber,
                Roles = roles.ToList(),
                ShowOnLeaderboard = user.ShowOnLeaderboard,
                CreatedAt = user.CreatedAt
            });
        }

        return Result<List<UserGetDto>>.Ok(result);
    }

    public async Task<Result<UserGetDto>> GetByIdAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null)
        {
            logger.LogWarning("User not found");
            return Result<UserGetDto>.Fail("User not found", ErrorType.NotFound);
        }

        var roles = await userManager.GetRolesAsync(user);
        return Result<UserGetDto>.Ok(new UserGetDto
        {
            Id = user.Id,
            Email = user.Email!,
            FullName = user.FullName!,
            PhoneNumber = user.PhoneNumber,
            AvatarPath = user.AvatarPath,
            ShowOnLeaderboard = user.ShowOnLeaderboard,
            CreatedAt = user.CreatedAt,
            Roles = roles.ToList()
        });
    }

    public async Task<Result<UserGetDto>> CreateAsync(UserCreateDto dto, string actingUserId, string actingUserRole)
    {
        var existing = await userManager.FindByEmailAsync(dto.Email);
        if (existing != null)
        {
            logger.LogWarning("Email already exists");
            return Result<UserGetDto>.Fail("Email already exists", ErrorType.Conflict);
        }

        if (!await roleManager.RoleExistsAsync(dto.Role))
        {
            logger.LogWarning("Role not found");
            return Result<UserGetDto>.Fail("Role not found", ErrorType.NotFound);
        }

        // Role hierarchy (access matrix section 1): SuperAdmin accounts are never
        // created through this API — only via seed/manual provisioning. Admin
        // accounts can only be created by a SuperAdmin; Admin themselves may only
        // create Student/Instructor. Moderator can't reach this endpoint at all
        // (ManageUsers policy already excludes it), so it isn't checked here.
        if (dto.Role == UserRoles.SuperAdmin)
        {
            logger.LogWarning("Attempted to create a SuperAdmin account via the API");
            return Result<UserGetDto>.Fail("SuperAdmin accounts cannot be created through this endpoint", ErrorType.Forbidden);
        }

        if (dto.Role == UserRoles.Admin && actingUserRole != UserRoles.SuperAdmin)
        {
            logger.LogWarning("Non-SuperAdmin attempted to create an Admin account");
            return Result<UserGetDto>.Fail("Only a SuperAdmin can create Admin accounts", ErrorType.Forbidden);
        }

        var user = new User
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            // Admin creates this account directly, so it is trusted immediately —
            // no confirmation e-mail round-trip is needed (this was the bug that made
            // every admin-created Instructor/Student account unable to log in).
            EmailConfirmed = true,
            PhoneNumber = dto.PhoneNumber
        };

        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                logger.LogWarning("Identity error: {Error}", error.Description);
            }
            return Result<UserGetDto>.Fail("Failed to create user", ErrorType.Validation);
        }

        await userManager.AddToRoleAsync(user, dto.Role);

        var actor = await userManager.FindByIdAsync(actingUserId);
        await auditLogService.LogAsync(
            actorUserId: actingUserId,
            actorName: actor?.FullName ?? actingUserRole,
            actorRole: actingUserRole,
            action: "UserCreated",
            entityType: "User",
            entityId: user.Id,
            description: $"{actingUserRole} {actor?.FullName ?? actingUserId} created {dto.Role} account {user.Email}");

        var roles = await userManager.GetRolesAsync(user);
        return Result<UserGetDto>.Ok(new UserGetDto
        {
            Id = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            ShowOnLeaderboard = user.ShowOnLeaderboard,
            CreatedAt = user.CreatedAt,
            Roles = roles.ToList()
        });
    }

    public async Task<Result<UserGetDto>> UpdateAsync(string id, UserUpdateDto dto, string actingUserId, string actingUserRole)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null)
        {
            logger.LogWarning("User not found");
            return Result<UserGetDto>.Fail("User not found", ErrorType.NotFound);
        }

        var existingRoles = await userManager.GetRolesAsync(user);

        // SuperAdmin accounts are read-only through this API — matrix says
        // SuperAdmin can only *view* other SuperAdmins, never edit/demote them
        // (prevents one compromised/rogue SuperAdmin session from locking out
        // another). Use a dedicated "edit my own profile" flow for self-service.
        if (existingRoles.Contains(UserRoles.SuperAdmin) && id != actingUserId)
        {
            logger.LogWarning("Attempted to edit a SuperAdmin account");
            return Result<UserGetDto>.Fail("SuperAdmin accounts cannot be edited through this endpoint", ErrorType.Forbidden);
        }

        // Admin accounts can only be edited by a SuperAdmin.
        if (existingRoles.Contains(UserRoles.Admin) && actingUserRole != UserRoles.SuperAdmin)
        {
            logger.LogWarning("Non-SuperAdmin attempted to edit an Admin account");
            return Result<UserGetDto>.Fail("Only a SuperAdmin can edit Admin accounts", ErrorType.Forbidden);
        }

        if (dto.FullName != null)
        {
            user.FullName = dto.FullName;
        }

        if (dto.Email != null)
        {
            // Bug fix: previously only Normalized* fields were updated, leaving
            // user.Email / user.UserName stale and inconsistent with NormalizedEmail
            // (which Identity actually uses for FindByEmailAsync lookups and the
            // unique-email index). Use Identity's own setters so both the raw and
            // normalized values stay in sync.
            await userManager.SetEmailAsync(user, dto.Email);
            await userManager.SetUserNameAsync(user, dto.Email);
        }

        user.PhoneNumber = dto.PhoneNumber;

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            logger.LogWarning("Failed to update user");
            return Result<UserGetDto>.Fail("Failed to update the user", ErrorType.Validation);
        }
        if (dto.Role != null)
        {
            if (!await roleManager.RoleExistsAsync(dto.Role))
            {
                return Result<UserGetDto>.Fail("Role not found", ErrorType.NotFound);
            }

            // Same hierarchy rule as CreateAsync: nobody is promoted to SuperAdmin
            // through this API, and only a SuperAdmin can promote someone to Admin.
            if (dto.Role == UserRoles.SuperAdmin)
            {
                return Result<UserGetDto>.Fail("Cannot promote a user to SuperAdmin through this endpoint", ErrorType.Forbidden);
            }
            if (dto.Role == UserRoles.Admin && actingUserRole != UserRoles.SuperAdmin)
            {
                return Result<UserGetDto>.Fail("Only a SuperAdmin can promote a user to Admin", ErrorType.Forbidden);
            }

            var currentRoles = await userManager.GetRolesAsync(user);
            if (!currentRoles.Contains(dto.Role))
            {
                var oldRole = currentRoles.FirstOrDefault() ?? "(none)";

                if (currentRoles.Any())
                {
                    await userManager.RemoveFromRolesAsync(user, currentRoles);
                }
                await userManager.AddToRoleAsync(user, dto.Role);

                var actor = await userManager.FindByIdAsync(actingUserId);
                await auditLogService.LogAsync(
                    actorUserId: actingUserId,
                    actorName: actor?.FullName ?? actingUserRole,
                    actorRole: actingUserRole,
                    action: "RoleChanged",
                    entityType: "User",
                    entityId: user.Id,
                    description: $"{actingUserRole} {actor?.FullName ?? actingUserId} changed Role of {user.FullName}: {oldRole} -> {dto.Role}",
                    oldValue: oldRole,
                    newValue: dto.Role);
            }
        }

        var roles = await userManager.GetRolesAsync(user);
        return Result<UserGetDto>.Ok(new UserGetDto
        {
            Id = user.Id,
            Email = user.Email!,
            FullName = user.FullName!,
            PhoneNumber = user.PhoneNumber,
            AvatarPath = user.AvatarPath,
            ShowOnLeaderboard = user.ShowOnLeaderboard,
            CreatedAt = user.CreatedAt,
            Roles = roles.ToList()
        });
    }

    public async Task<Result<bool>> DeleteAsync(string id, string actingUserId, string actingUserRole)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null)
        {
            logger.LogWarning("User not found");
            return Result<bool>.Fail("User not found", ErrorType.NotFound);
        }

        if (id == actingUserId)
        {
            logger.LogWarning("Attempted to delete own account");
            return Result<bool>.Fail("You cannot delete your own account", ErrorType.Forbidden);
        }

        var roles = await userManager.GetRolesAsync(user);

        // SuperAdmin accounts are never deletable through this API — matrix:
        // "R (не удалить себя/других)". Removing a SuperAdmin is a manual/DB-level
        // operation, not something reachable from the admin UI.
        if (roles.Contains(UserRoles.SuperAdmin))
        {
            logger.LogWarning("Attempted to delete a SuperAdmin account");
            return Result<bool>.Fail("SuperAdmin accounts cannot be deleted through this endpoint", ErrorType.Forbidden);
        }

        // Admin accounts can only be deleted by a SuperAdmin (previously this
        // blocked ALL Admin deletion outright, which also blocked SuperAdmin).
        if (roles.Contains(UserRoles.Admin) && actingUserRole != UserRoles.SuperAdmin)
        {
            logger.LogWarning("Non-SuperAdmin attempted to delete an Admin account");
            return Result<bool>.Fail("Only a SuperAdmin can delete an Admin account", ErrorType.Forbidden);
        }

        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            logger.LogWarning("Failed to delete user");
            return Result<bool>.Fail("Failed to delete the user", ErrorType.Validation);
        }

        var actor = await userManager.FindByIdAsync(actingUserId);
        await auditLogService.LogAsync(
            actorUserId: actingUserId,
            actorName: actor?.FullName ?? actingUserRole,
            actorRole: actingUserRole,
            action: "UserDeleted",
            entityType: "User",
            entityId: id,
            description: $"{actingUserRole} {actor?.FullName ?? actingUserId} deleted {(roles.FirstOrDefault() ?? "user")} account {user.Email}");

        logger.LogInformation("User deleted");
        return Result<bool>.Ok(true);
    }
}