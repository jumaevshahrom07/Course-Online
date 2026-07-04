using Application.DTOs.UserDto;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace RazorApp.Pages.Users;

public class Create(IUserService userService) : PageModel
{
    [BindProperty]
    public UserCreateDto Input { get; set; } = new();

    private string ActingUserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    private string ActingUserRole => User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (string.IsNullOrEmpty(Input.Role))
        {
            ModelState.AddModelError("Input.Role", "Select role");
            return Page();
        }

        var result = await userService.CreateAsync(Input, ActingUserId, ActingUserRole);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "User creation failed.");
            return Page();
        }

        return RedirectToPage("./Index");
    }
}