using Microsoft.AspNetCore.Mvc;
using MvcApp.Filters;
using MvcApp.Models.Category;
using MvcApp.Services;

namespace MvcApp.Controllers;

[JwtSessionAuthorize]
public class CategoriesController : Controller
{
    private readonly IApiService _apiService;

    public CategoriesController(IApiService apiService)
    {
        _apiService = apiService;
    }

    private void SetCommonViewData(string description = "Manage course categories")
    {
        ViewData["Title"] = "Categories";
        ViewData["ActiveMenu"] = "Categories";
        ViewData["PageDescription"] = description;
    }

    // GET /Categories?search=...
    public async Task<IActionResult> Index(string? search)
    {
        SetCommonViewData();

        var url = "api/Category";
        if (!string.IsNullOrWhiteSpace(search))
        {
            url += $"?name={Uri.EscapeDataString(search)}";
        }

        var response = await _apiService.GetAsync<List<CategoryDto>>(url);
        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось загрузить категории.";
        }

        ViewBag.Search = search;

        return View(response.Data ?? new List<CategoryDto>());
    }

    public IActionResult Create()
    {
        SetCommonViewData("Create a new category");
        ViewData["ButtonText"] = "Save Category";
        return View(new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        SetCommonViewData("Create a new category");
        ViewData["ButtonText"] = "Save Category";

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var response = await _apiService.PostAsync<object>("api/Category", new
        {
            name = model.Name,
            description = model.Description
        });

        if (!response.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось создать категорию.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Категория успешно создана.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        SetCommonViewData("Edit category");
        ViewData["ButtonText"] = "Update Category";

        var response = await _apiService.GetAsync<List<CategoryDto>>("api/Category");
        var category = response.Data?.FirstOrDefault(c => c.Id == id);
        if (category is null)
        {
            TempData["ErrorMessage"] = "Категория не найдена.";
            return RedirectToAction(nameof(Index));
        }

        return View(new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, CategoryFormViewModel model)
    {
        SetCommonViewData("Edit category");
        ViewData["ButtonText"] = "Update Category";

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var response = await _apiService.PutAsync<object>("api/Category", new
        {
            id,
            name = model.Name,
            description = model.Description
        });

        if (!response.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось обновить категорию.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Категория успешно обновлена.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(Guid id)
    {
        SetCommonViewData("Category details");

        var response = await _apiService.GetAsync<List<CategoryDto>>("api/Category");
        var category = response.Data?.FirstOrDefault(c => c.Id == id);
        if (category is null)
        {
            TempData["ErrorMessage"] = "Категория не найдена.";
            return RedirectToAction(nameof(Index));
        }

        return View(category);
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        SetCommonViewData("Delete category");

        var response = await _apiService.GetAsync<List<CategoryDto>>("api/Category");
        var category = response.Data?.FirstOrDefault(c => c.Id == id);
        if (category is null)
        {
            TempData["ErrorMessage"] = "Категория не найдена.";
            return RedirectToAction(nameof(Index));
        }

        return View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var response = await _apiService.DeleteAsync<object>($"api/Category/{id}");

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось удалить категорию.";
        }
        else
        {
            TempData["SuccessMessage"] = "Категория успешно удалена.";
        }

        return RedirectToAction(nameof(Index));
    }
}
