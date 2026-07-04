using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MvcApp.Filters;
using MvcApp.Models.User;
using MvcApp.Services;

namespace MvcApp.Controllers;

[JwtSessionAuthorize]
public class UsersController : Controller
{
    private readonly IApiService _apiService;
    private static readonly string[] AvailableRoles = { "Admin", "Instructor", "Student" };

    public UsersController(IApiService apiService)
    {
        _apiService = apiService;
    }

    private void SetCommonViewData(string description = "Manage platform users")
    {
        ViewData["Title"] = "Users";
        ViewData["ActiveMenu"] = "Users";
        ViewData["PageDescription"] = description;
    }

    public async Task<IActionResult> Index(string? search, string? role)
    {
        SetCommonViewData();

        var response = await _apiService.GetAsync<List<UserDto>>("api/users");
        var users = response.Data ?? new List<UserDto>();

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось загрузить пользователей.";
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            users = users.Where(u =>
                u.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (!string.IsNullOrWhiteSpace(role))
        {
            users = users.Where(u => u.Roles.Contains(role)).ToList();
        }

        ViewBag.Roles = new SelectList(AvailableRoles, role);
        ViewBag.Search = search;
        ViewBag.Role = role;

        return View(users);
    }

    public IActionResult Create()
    {
        SetCommonViewData("Add a new user");
        ViewData["ButtonText"] = "Create User";
        ViewBag.Roles = new SelectList(AvailableRoles);

        return View(new UserCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserCreateViewModel model)
    {
        SetCommonViewData("Add a new user");
        ViewData["ButtonText"] = "Create User";

        if (!ModelState.IsValid)
        {
            ViewBag.Roles = new SelectList(AvailableRoles, model.Role);
            return View(model);
        }

        var response = await _apiService.PostAsync<object>("api/users", new
        {
            fullName = model.FullName,
            email = model.Email,
            phoneNumber = model.PhoneNumber,
            password = model.Password,
            confirmPassword = model.ConfirmPassword,
            role = model.Role
        });

        if (!response.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось создать пользователя.");
            ViewBag.Roles = new SelectList(AvailableRoles, model.Role);
            return View(model);
        }

        TempData["SuccessMessage"] = "Пользователь успешно создан.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(string id)
    {
        SetCommonViewData("User details");

        var response = await _apiService.GetAsync<UserDto>($"api/users/{id}");
        if (!response.IsSuccess || response.Data is null)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Пользователь не найден.";
            return RedirectToAction(nameof(Index));
        }

        return View(response.Data);
    }

    public async Task<IActionResult> EditRole(string id)
    {
        SetCommonViewData("Edit user profile and role");
        ViewData["ButtonText"] = "Save Changes";

        var response = await _apiService.GetAsync<UserDto>($"api/users/{id}");
        if (!response.IsSuccess || response.Data is null)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Пользователь не найден.";
            return RedirectToAction(nameof(Index));
        }

        var user = response.Data;
        ViewBag.Roles = new SelectList(AvailableRoles, user.Roles.FirstOrDefault());

        return View(new EditRoleViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Role = user.Roles.FirstOrDefault() ?? "Student"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditRole(string id, EditRoleViewModel model)
    {
        SetCommonViewData("Edit user profile and role");
        ViewData["ButtonText"] = "Save Changes";

        if (!ModelState.IsValid)
        {
            ViewBag.Roles = new SelectList(AvailableRoles, model.Role);
            return View(model);
        }

        var response = await _apiService.PutAsync<UserDto>($"api/users/{id}", new
        {
            fullName = model.FullName,
            email = model.Email,
            phoneNumber = model.PhoneNumber,
            role = model.Role
        });

        if (!response.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось обновить роль пользователя.");
            ViewBag.Roles = new SelectList(AvailableRoles, model.Role);
            return View(model);
        }

        TempData["SuccessMessage"] = "Роль пользователя успешно обновлена.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(string id)
    {
        SetCommonViewData("Delete user");

        var response = await _apiService.GetAsync<UserDto>($"api/users/{id}");
        if (!response.IsSuccess || response.Data is null)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Пользователь не найден.";
            return RedirectToAction(nameof(Index));
        }

        return View(response.Data);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var response = await _apiService.DeleteAsync<object>($"api/users/{id}");

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось удалить пользователя.";
        }
        else
        {
            TempData["SuccessMessage"] = "Пользователь успешно удалён.";
        }

        return RedirectToAction(nameof(Index));
    }
}