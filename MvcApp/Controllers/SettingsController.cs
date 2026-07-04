using Microsoft.AspNetCore.Mvc;
using MvcApp.Filters;
using MvcApp.Models.Account;
using MvcApp.Models.Settings;
using MvcApp.Services;

namespace MvcApp.Controllers;

/// <summary>
/// One Settings page shared by Admin, Instructor and Student — profile summary,
/// appearance (theme/language, handled client-side by site.js), and change password
/// (delegates to POST api/auth/change-password, which works for any logged-in user).
/// </summary>
[JwtSessionAuthorize(Roles = new[] { "SuperAdmin", "Admin", "Instructor", "Student", "Moderator" })]
public class SettingsController : Controller
{
    private readonly IApiService _apiService;
    private readonly string _backendBaseUrl;

    public SettingsController(IApiService apiService, IConfiguration configuration)
    {
        _apiService = apiService;
        _backendBaseUrl = (configuration["BackendApi:BaseUrl"] ?? "").TrimEnd('/');
    }

    private string? BuildAvatarUrl()
    {
        var avatarPath = HttpContext.Session.GetString("AvatarPath");
        if (string.IsNullOrWhiteSpace(avatarPath))
        {
            return null;
        }

        return avatarPath.StartsWith("http") ? avatarPath : $"{_backendBaseUrl}{avatarPath}";
    }

    private void SetCommonViewData()
    {
        ViewData["Title"] = "Settings";
        ViewData["ActiveMenu"] = "Settings";
        ViewData["PageDescription"] = "Your profile, appearance and security";
    }

    public async Task<IActionResult> Index()
    {
        SetCommonViewData();

        // Always re-fetch from the DB via /api/auth/me rather than trusting
        // Session — Session is server-memory and gets wiped on every app
        // restart (common during development), which used to make the
        // avatar/leaderboard preference look like it "didn't save" even
        // though it was sitting in the database the whole time.
        var meResponse = await _apiService.GetAsync<UserGetDto>("api/auth/me");

        string fullName, email, avatarPath, phoneNumber, language;
        bool showOnLeaderboard, emailNotif, inAppNotif;

        if (meResponse.IsSuccess && meResponse.Data is not null)
        {
            fullName = meResponse.Data.FullName;
            email = meResponse.Data.Email;
            avatarPath = meResponse.Data.AvatarPath ?? "";
            showOnLeaderboard = meResponse.Data.ShowOnLeaderboard;
            phoneNumber = meResponse.Data.PhoneNumber ?? "";
            language = meResponse.Data.Language;
            emailNotif = meResponse.Data.EmailNotificationsEnabled;
            inAppNotif = meResponse.Data.InAppNotificationsEnabled;

            // Keep Session in sync so other pages that DO still read from
            // Session (sidebar, topbar) show the same fresh values too.
            HttpContext.Session.SetString("FullName", fullName);
            HttpContext.Session.SetString("Email", email);
            HttpContext.Session.SetString("AvatarPath", avatarPath);
            HttpContext.Session.SetString("ShowOnLeaderboard", showOnLeaderboard.ToString());
        }
        else
        {
            // Fall back to whatever Session has if the API call fails for
            // some reason (e.g. transient network hiccup) rather than
            // showing a blank profile.
            fullName = HttpContext.Session.GetString("FullName") ?? "";
            email = HttpContext.Session.GetString("Email") ?? "";
            avatarPath = HttpContext.Session.GetString("AvatarPath") ?? "";
            showOnLeaderboard = HttpContext.Session.GetString("ShowOnLeaderboard") != "False";
            phoneNumber = "";
            language = "ru";
            emailNotif = true;
            inAppNotif = true;
        }

        var vm = new SettingsViewModel
        {
            Profile = new ProfileSummaryViewModel
            {
                FullName = fullName,
                Email = email,
                PhoneNumber = phoneNumber,
                Role = HttpContext.Session.GetString("Role") ?? "",
                AvatarUrl = BuildAvatarUrl(),
                ShowOnLeaderboard = showOnLeaderboard,
                EmailNotificationsEnabled = emailNotif,
                InAppNotificationsEnabled = inAppNotif,
                Language = language
            },
            ProfileForm = new EditProfileViewModel { FullName = fullName, PhoneNumber = phoneNumber },
            PreferencesForm = new PreferencesViewModel { EmailNotificationsEnabled = emailNotif, InAppNotificationsEnabled = inAppNotif, Language = language }
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(EditProfileViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Проверьте поля формы.";
            return RedirectToAction(nameof(Index));
        }

        var response = await _apiService.PutAsync<UserGetDto>("api/auth/me/profile", new
        {
            fullName = model.FullName,
            phoneNumber = model.PhoneNumber
        });

        if (response.IsSuccess)
        {
            HttpContext.Session.SetString("FullName", model.FullName);
            TempData["SuccessMessage"] = "Профиль обновлён.";
        }
        else
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось обновить профиль.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePreferences(PreferencesViewModel model)
    {
        var response = await _apiService.PutAsync<UserGetDto>("api/auth/me/preferences", new
        {
            emailNotificationsEnabled = model.EmailNotificationsEnabled,
            inAppNotificationsEnabled = model.InAppNotificationsEnabled,
            language = model.Language
        });

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Настройки сохранены." : (response.ErrorMessage ?? "Не удалось сохранить настройки.");

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAccount(DeleteAccountViewModel model)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(model.Password))
        {
            TempData["ErrorMessage"] = "Введите пароль для подтверждения.";
            return RedirectToAction(nameof(Index));
        }

        var response = await _apiService.DeleteAsync<object>($"api/auth/me?password={Uri.EscapeDataString(model.Password)}");

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось удалить аккаунт. Проверьте пароль.";
            return RedirectToAction(nameof(Index));
        }

        HttpContext.Session.Clear();
        TempData["InfoMessage"] = "Ваш аккаунт удалён.";
        return RedirectToAction("Login", "Account");
    }

    // Design spec 2.5 — self-service leaderboard privacy toggle, Student only
    // (the underlying WebApi endpoint doesn't restrict by role, but showing
    // this control to non-Students would be confusing since only Students
    // appear on a leaderboard at all).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLeaderboardVisibility(bool show)
    {
        var response = await _apiService.PatchAsync<bool>($"api/auth/leaderboard-visibility?show={show}");

        if (response.IsSuccess)
        {
            HttpContext.Session.SetString("ShowOnLeaderboard", show.ToString());
            TempData["SuccessMessage"] = show
                ? "Вы снова видны в топ-студентах."
                : "Вы скрыты из топ-студентов для других учеников.";
        }
        else
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось изменить настройку.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadAvatar(IFormFile? avatarFile)
    {
        if (avatarFile is null || avatarFile.Length == 0)
        {
            TempData["ErrorMessage"] = "Выберите файл изображения.";
            return RedirectToAction(nameof(Index));
        }

        var response = await _apiService.PostFileAsync<AvatarResponseDto>("api/v1/avatars/upload", avatarFile);

        if (!response.IsSuccess || response.Data is null)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось загрузить фото.";
            return RedirectToAction(nameof(Index));
        }

        // AvatarUrl from the API is already absolute (backend baseUrl + path) — store the
        // path part in session so BuildAvatarUrl() stays consistent with the login flow.
        var avatarPath = response.Data.AvatarUrl;
        var pathOnly = avatarPath;
        var schemeIndex = avatarPath.IndexOf("://", StringComparison.Ordinal);
        if (schemeIndex >= 0)
        {
            var afterScheme = avatarPath[(schemeIndex + 3)..];
            var slashIndex = afterScheme.IndexOf('/');
            pathOnly = slashIndex >= 0 ? afterScheme[slashIndex..] : "";
        }

        HttpContext.Session.SetString("AvatarPath", pathOnly);
        TempData["SuccessMessage"] = "Фото профиля обновлено.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAvatar()
    {
        var response = await _apiService.DeleteAsync<object>("api/v1/avatars");

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось удалить фото.";
        }
        else
        {
            HttpContext.Session.SetString("AvatarPath", "");
            TempData["SuccessMessage"] = "Фото профиля удалено.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(SettingsViewModel model)
    {
        SetCommonViewData();

        model.Profile = new ProfileSummaryViewModel
        {
            FullName = HttpContext.Session.GetString("FullName") ?? "",
            Email = HttpContext.Session.GetString("Email") ?? "",
            Role = HttpContext.Session.GetString("Role") ?? "",
            AvatarUrl = BuildAvatarUrl()
        };

        if (!ModelState.IsValid)
        {
            return View(nameof(Index), model);
        }

        var response = await _apiService.PostAsync<object>("api/auth/change-password", new
        {
            oldPassword = model.PasswordForm.OldPassword,
            newPassword = model.PasswordForm.NewPassword
        });

        if (!response.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Could not change the password.");
            return View(nameof(Index), model);
        }

        TempData["SuccessMessage"] = "Password updated successfully.";
        return RedirectToAction(nameof(Index));
    }
}
