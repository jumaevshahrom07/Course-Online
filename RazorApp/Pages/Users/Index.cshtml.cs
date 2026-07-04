using Infrastructure.Persistence.DataContext;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Application.Interfaces;
using Application.DTOs.UserDto;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace RazorApp.Pages.Users;

public class Index(IUserService userService) : PageModel
{
    public List<UserGetDto> Users { get; set; } = new();

    private string ActingUserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    private string ActingUserRole => User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

    public async Task OnGetAsync()
    {
        var result = await userService.GetAllAsync();

        if (result.IsSuccess)
        {
            Users = result.Data ?? [];
        }
    }

    // ───────────────── CREATE (AJAX, JSON response) ─────────────────
    public async Task<IActionResult> OnPostCreateUserAsync([FromForm] UserCreateDto input)
    {
        if (!ModelState.IsValid)
        {
            return new JsonResult(new { success = false, errors = GetErrors() });
        }

        if (string.IsNullOrEmpty(input.Role))
        {
            return new JsonResult(new
            {
                success = false,
                errors = new Dictionary<string, string> { { "input.Role", "Select a role" } }
            });
        }

        var result = await userService.CreateAsync(input, ActingUserId, ActingUserRole);

        if (!result.IsSuccess)
        {
            return new JsonResult(new
            {
                success = false,
                errors = new Dictionary<string, string> { { "", result.Error ?? "User creation failed." } }
            });
        }

        return new JsonResult(new { success = true });
    }

    // ───────────────── EDIT (AJAX, JSON response) ─────────────────
    public async Task<IActionResult> OnPostEditUserAsync([FromForm] string id, [FromForm] UserUpdateDto input)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return new JsonResult(new
            {
                success = false,
                errors = new Dictionary<string, string> { { "", "Missing user id." } }
            });
        }

        if (!ModelState.IsValid)
        {
            return new JsonResult(new { success = false, errors = GetErrors() });
        }

        var result = await userService.UpdateAsync(id, input, ActingUserId, ActingUserRole);

        if (!result.IsSuccess)
        {
            return new JsonResult(new
            {
                success = false,
                errors = new Dictionary<string, string> { { "", result.Error ?? "Update failed." } }
            });
        }

        return new JsonResult(new { success = true });
    }

    // ───────────────── DELETE (AJAX, JSON response) ─────────────────
    public async Task<IActionResult> OnPostDeleteUserAsync([FromForm] Guid id)
    {
        var result = await userService.DeleteAsync(id.ToString(), ActingUserId, ActingUserRole);

        if (!result.IsSuccess)
        {
            return new JsonResult(new { success = false, error = result.Error ?? "Delete failed." });
        }

        return new JsonResult(new { success = true });
    }

    // ───────────────── Old server-rendered delete (kept as fallback, not used by modal JS) ─────────────────
    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        var result = await userService.DeleteAsync(id.ToString(), ActingUserId, ActingUserRole);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Delete failed");
            return Page();
        }

        return RedirectToPage();
    }

    private Dictionary<string, string> GetErrors()
    {
        return ModelState
            .Where(kv => kv.Value is { Errors.Count: > 0 })
            .ToDictionary(kv => kv.Key, kv => kv.Value!.Errors.First().ErrorMessage);
    }
}