using Application.DTOs.Auth;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorApp.Pages.Account;

public class RegisterModel(IAuthService authService,
    SignInManager<User> signInManager,
    UserManager<User> userManager) : PageModel
{
    [BindProperty]
    public RegisterDto Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToPage("/Dashboard/Index");

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var result = await authService.RegisterAsync(Input);

        if (!result.IsSuccess)
        {
            ErrorMessage = result.Error ?? "Ошибка регистрации.";
            return Page();
        }

        await signInManager.PasswordSignInAsync(
            Input.Email, Input.Password, isPersistent: true, lockoutOnFailure: false);

        var user = await userManager.FindByEmailAsync(Input.Email);
        var roles = await userManager.GetRolesAsync(user!);

        if (roles.Contains("Admin"))
            return RedirectToPage("/Dashboard/Index");
        if (roles.Contains("Instructor"))
            return RedirectToPage("/Instructor/Index"); 

        return RedirectToPage("/Student/Index"); 
    }
}