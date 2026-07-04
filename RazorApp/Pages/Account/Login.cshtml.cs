using Application.DTOs.Auth;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorApp.Pages.Account;

public class LoginModel(SignInManager<User> signInManager,
    UserManager<User> userManager) : PageModel
{
    [BindProperty]
    public LoginDto Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    // OnGet — просто показываем форму, БЕЗ редиректов
    public void OnGet(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return Page();

        var result = await signInManager.PasswordSignInAsync(
            Input.Email, Input.Password, isPersistent: true, lockoutOnFailure: false);

        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            var user = await userManager.FindByEmailAsync(Input.Email);
            var roles = await userManager.GetRolesAsync(user!);

            if (roles.Contains("Admin"))
                return RedirectToPage("/Dashboard/Index");
            if (roles.Contains("Instructor"))
                return RedirectToPage("/Instructor/Index");

            return RedirectToPage("/Student/Index");
        }

        ErrorMessage = result.IsLockedOut
            ? "Аккаунт заблокирован."
            : "Неверный email или пароль.";

        return Page();
    }
}