using Application.DTOs.UserDto;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace RazorApp.Pages.Users;

public class Edit(IUserService userService) : PageModel
{
    [BindProperty]
    public UserUpdateDto Input { get; set; } = new();

    [BindProperty]
    public string UserId { get; set; } = string.Empty;

    private string ActingUserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    private string ActingUserRole => User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

    public async Task<IActionResult> OnGetAsync(string id)
    {
        if (string.IsNullOrEmpty(id)) return RedirectToPage("./Index");

        var result = await userService.GetByIdAsync(id);
        if (!result.IsSuccess || result.Data == null)
        {
            return RedirectToPage("./Index");
        }

        UserId = result.Data.Id;
        Input = new UserUpdateDto
        {
            FullName = result.Data.FullName ?? string.Empty,
            Email = result.Data.Email ?? string.Empty,
            Role = result.Data.Roles?.FirstOrDefault() ?? "Student"
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var result = await userService.UpdateAsync(UserId, Input, ActingUserId, ActingUserRole);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Ошибка при обновлении.");
            return Page();
        }

        return RedirectToPage("./Index");
    }
}