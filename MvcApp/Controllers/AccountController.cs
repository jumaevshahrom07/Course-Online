using Microsoft.AspNetCore.Mvc;
using MvcApp.Models.Account;
using MvcApp.Services;

namespace MvcApp.Controllers;

public class AccountController : Controller
{
    private readonly IApiService _apiService;

    public AccountController(IApiService apiService)
    {
        _apiService = apiService;
    }

    // ────────────────────────────────────────────
    // LOGIN / LOGOUT
    // ────────────────────────────────────────────

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (!string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
            return RedirectToAction("Index", HomeControllerFor(HttpContext.Session.GetString("Role") ?? "Student"));

        ViewData["Title"] = "Login";
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AutoValidateAntiforgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        ViewData["Title"] = "Login";

        if (!ModelState.IsValid)
            return View(model);

        var response = await _apiService.PostAsync<AuthResponseDto>("api/auth/login", new
        {
            email    = model.Email,
            password = model.Password
        });

        if (!response.IsSuccess || response.Data is null)
        {
            ModelState.AddModelError(string.Empty,
                response.ErrorMessage ?? "Login failed. Please check your email and password.");
            return View(model);
        }

        var auth = response.Data;
        var primaryRole = auth.User.Roles.FirstOrDefault() ?? "Student";

        HttpContext.Session.SetString("Token",    auth.Token);
        HttpContext.Session.SetString("Role",     primaryRole);
        HttpContext.Session.SetString("UserId",   auth.User.Id);
        HttpContext.Session.SetString("FullName", auth.User.FullName);
        HttpContext.Session.SetString("Email",    auth.User.Email);
        HttpContext.Session.SetString("AvatarPath", auth.User.AvatarPath ?? "");
        HttpContext.Session.SetString("ShowOnLeaderboard", auth.User.ShowOnLeaderboard.ToString());

        TempData["SuccessMessage"] = $"Welcome back, {auth.User.FullName}!";

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        return RedirectToAction("Index", HomeControllerFor(primaryRole));
    }

    /// <summary>Each role lands on its own dashboard after signing in.</summary>
    private static string HomeControllerFor(string role) => role switch
    {
        "SuperAdmin" => "Dashboard",
        "Admin"      => "Dashboard",
        "Moderator"  => "Reviews",
        "Instructor" => "Instructor",
        _            => "Student"
    };

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["InfoMessage"] = "You have been signed out.";
        return RedirectToAction("Login");
    }

    // ────────────────────────────────────────────
    // IMPERSONATION (SuperAdmin support tool, design spec 2.1)
    // ────────────────────────────────────────────

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Impersonate(string userId)
    {
        if (HttpContext.Session.GetString("Role") != "SuperAdmin")
        {
            return Forbid();
        }

        var response = await _apiService.PostAsync<AuthResponseDto>($"api/auth/impersonate/{userId}", null);
        if (!response.IsSuccess || response.Data is null)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось войти как этот пользователь.";
            return RedirectToAction("Index", "Users");
        }

        var auth = response.Data;
        var targetRole = auth.User.Roles.FirstOrDefault() ?? "Student";

        // Stash the real SuperAdmin session so "Stop impersonating" can restore
        // it exactly — only if we're not already impersonating (no nesting).
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("OriginalToken")))
        {
            HttpContext.Session.SetString("OriginalToken", HttpContext.Session.GetString("Token") ?? "");
            HttpContext.Session.SetString("OriginalRole", HttpContext.Session.GetString("Role") ?? "");
            HttpContext.Session.SetString("OriginalUserId", HttpContext.Session.GetString("UserId") ?? "");
            HttpContext.Session.SetString("OriginalFullName", HttpContext.Session.GetString("FullName") ?? "");
        }

        HttpContext.Session.SetString("Token", auth.Token);
        HttpContext.Session.SetString("Role", targetRole);
        HttpContext.Session.SetString("UserId", auth.User.Id);
        HttpContext.Session.SetString("FullName", auth.User.FullName);
        HttpContext.Session.SetString("Email", auth.User.Email);
        HttpContext.Session.SetString("AvatarPath", auth.User.AvatarPath ?? "");
        HttpContext.Session.SetString("ShowOnLeaderboard", auth.User.ShowOnLeaderboard.ToString());

        TempData["InfoMessage"] = $"Вы вошли как {auth.User.FullName} (impersonation).";
        return RedirectToAction("Index", HomeControllerFor(targetRole));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult StopImpersonating()
    {
        var originalToken = HttpContext.Session.GetString("OriginalToken");
        if (string.IsNullOrEmpty(originalToken))
        {
            return RedirectToAction("Login");
        }

        HttpContext.Session.SetString("Token", originalToken);
        HttpContext.Session.SetString("Role", HttpContext.Session.GetString("OriginalRole") ?? "SuperAdmin");
        HttpContext.Session.SetString("UserId", HttpContext.Session.GetString("OriginalUserId") ?? "");
        HttpContext.Session.SetString("FullName", HttpContext.Session.GetString("OriginalFullName") ?? "");

        HttpContext.Session.Remove("OriginalToken");
        HttpContext.Session.Remove("OriginalRole");
        HttpContext.Session.Remove("OriginalUserId");
        HttpContext.Session.Remove("OriginalFullName");

        TempData["InfoMessage"] = "Вы вернулись в свой аккаунт SuperAdmin.";
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        ViewData["Title"] = "Access Denied";
        return View();
    }

    // ────────────────────────────────────────────
    // CREATE ACCOUNT
    // ────────────────────────────────────────────

    [HttpGet]
    public IActionResult Register()
    {
        if (!string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
            return RedirectToAction("Index", HomeControllerFor(HttpContext.Session.GetString("Role") ?? "Student"));

        ViewData["Title"] = "Create Account";
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        ViewData["Title"] = "Create Account";

        if (!ModelState.IsValid)
            return View(model);

        // Defensive: only Student/Instructor can be self-registered.
        var role = model.Role == "Instructor" ? "Instructor" : "Student";

        var response = await _apiService.PostAsync<object>("api/auth/register", new
        {
            fullName        = model.FullName,
            email           = model.Email,
            password        = model.Password,
            confirmPassword = model.ConfirmPassword,
            role            = role
        });

        if (!response.IsSuccess)
        {
            ModelState.AddModelError(string.Empty,
                response.ErrorMessage ?? "Could not create the account. Please try again.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Account created! You can sign in right away.";
        return RedirectToAction("Login");
    }

    // ────────────────────────────────────────────
    // STEP 1 — FORGOT PASSWORD
    // ────────────────────────────────────────────

    [HttpGet]
    public IActionResult ForgotPassword()
    {
        ViewData["Title"] = "Forgot Password";
        return View(new ForgotPasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        ViewData["Title"] = "Forgot Password";

        if (!ModelState.IsValid)
            return View(model);

        // Always show "success" message to avoid email enumeration
        var response = await _apiService.PostAsync<object>("api/auth/forgot-password", new
        {
            email = model.Email
        });

        if (!response.IsSuccess)
        {
            // Surface real errors (e.g. rate-limit) but not "user not found"
            if (response.StatusCode != 404)
                ModelState.AddModelError(string.Empty,
                    response.ErrorMessage ?? "Something went wrong. Please try again.");

            if (!ModelState.IsValid)
                return View(model);
        }

        TempData["VerifyEmail"] = model.Email;
        TempData["InfoMessage"] = "If that email exists, a verification code has been sent.";
        return RedirectToAction("VerifyCode");
    }

    // ────────────────────────────────────────────
    // STEP 2 — VERIFY CODE  (+ Resend Code)
    // ────────────────────────────────────────────

    [HttpGet]
    public IActionResult VerifyCode()
    {
        ViewData["Title"] = "Enter Verification Code";

        var email = TempData.Peek("VerifyEmail") as string;
        if (string.IsNullOrEmpty(email))
            return RedirectToAction("ForgotPassword");

        return View(new VerifyCodeViewModel { Email = email });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyCode(VerifyCodeViewModel model)
    {
        ViewData["Title"] = "Enter Verification Code";

        if (!ModelState.IsValid)
            return View(model);

        var response = await _apiService.PostAsync<object>("api/auth/verify-code", new
        {
            email = model.Email,
            code  = model.Code
        });

        if (!response.IsSuccess)
        {
            ModelState.AddModelError(string.Empty,
                response.ErrorMessage ?? "Invalid or expired code. Please try again.");
            return View(model);
        }

        TempData["ResetEmail"] = model.Email;
        TempData["ResetCode"]  = model.Code;
        return RedirectToAction("ResetPassword");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendCode(string email)
    {
        if (!string.IsNullOrEmpty(email))
        {
            await _apiService.PostAsync<object>("api/auth/forgot-password", new { email });
            TempData["SuccessMessage"] = "A new code has been sent to your email.";
        }

        TempData["VerifyEmail"] = email;
        return RedirectToAction("VerifyCode");
    }

    // ────────────────────────────────────────────
    // STEP 3 — RESET PASSWORD
    // ────────────────────────────────────────────

    [HttpGet]
    public IActionResult ResetPassword()
    {
        ViewData["Title"] = "Reset Password";

        var email = TempData.Peek("ResetEmail") as string;
        var code  = TempData.Peek("ResetCode")  as string;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(code))
            return RedirectToAction("ForgotPassword");

        return View(new ResetPasswordViewModel { Email = email, Code = code });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        ViewData["Title"] = "Reset Password";

        if (!ModelState.IsValid)
            return View(model);

        var response = await _apiService.PostAsync<object>("api/auth/reset-password", new
        {
            email           = model.Email,
            code            = model.Code,
            password        = model.NewPassword,
            confirmPassword = model.ConfirmPassword
        });

        if (!response.IsSuccess)
        {
            ModelState.AddModelError(string.Empty,
                response.ErrorMessage ?? "Could not reset password. The link may have expired.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Password reset successfully. Please sign in with your new password.";
        return RedirectToAction("Login");
    }
}