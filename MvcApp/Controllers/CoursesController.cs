using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MvcApp.Filters;
using MvcApp.Models.Category;
using MvcApp.Models.Common;
using MvcApp.Models.Course;
using MvcApp.Services;

namespace MvcApp.Controllers;

[JwtSessionAuthorize]
public class CoursesController : Controller
{
    private readonly IApiService _apiService;

    public CoursesController(IApiService apiService)
    {
        _apiService = apiService;
    }

    private void SetCommonViewData(string description = "Manage all courses from backend API")
    {
        ViewData["Title"] = "Courses";
        ViewData["ActiveMenu"] = "Courses";
        ViewData["PageDescription"] = description;
    }

    private async Task LoadCategoriesDropdownAsync(Guid? selectedId = null)
    {
        var response = await _apiService.GetAsync<List<CategoryDto>>("api/Category");
        var categories = response.Data ?? new List<CategoryDto>();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
    }



    // GET /Courses?search=&categoryId=&level=&isPublished=&page=
    public async Task<IActionResult> Index(CourseFilterViewModel filter)
    {
        SetCommonViewData();

        if (filter.Page < 1) filter.Page = 1;
        if (filter.PageSize < 1) filter.PageSize = 10;

        var query = new List<string>
        {
            $"page={filter.Page}",
            $"pageSize={filter.PageSize}"
        };

        if (!string.IsNullOrWhiteSpace(filter.Search))
            query.Add($"search={Uri.EscapeDataString(filter.Search)}");
        if (filter.CategoryId.HasValue)
            query.Add($"categoryId={filter.CategoryId}");
        if (filter.Level.HasValue)
            query.Add($"level={(int)filter.Level}");
        if (filter.IsPublished.HasValue)
            query.Add($"isPublished={filter.IsPublished.Value.ToString().ToLower()}");

        var url = "api/courses?" + string.Join("&", query);

        var response = await _apiService.GetAsync<PagedResultViewModel<CourseDto>>(url);
        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось загрузить курсы.";
        }

        await LoadCategoriesDropdownAsync(filter.CategoryId);
        ViewBag.Levels = new SelectList(Enum.GetValues(typeof(CourseLevel)).Cast<CourseLevel>()
            .Select(l => new { Id = (int)l, Name = l.ToString() }), "Id", "Name", filter.Level.HasValue ? (int)filter.Level : null);

        ViewBag.Search = filter.Search;
        ViewBag.CategoryId = filter.CategoryId;
        ViewBag.Level = filter.Level;
        ViewBag.IsPublished = filter.IsPublished;

        var vm = new CourseIndexViewModel
        {
            Filter = filter,
            Result = response.Data ?? new PagedResultViewModel<CourseDto>()
        };

        return View(vm);
    }

    public async Task<IActionResult> Create()
    {
        SetCommonViewData("Create a new course");
        ViewData["ButtonText"] = "Save Course";
        await LoadCategoriesDropdownAsync();
        ViewBag.Levels = new SelectList(Enum.GetValues(typeof(CourseLevel)).Cast<CourseLevel>(), CourseLevel.Beginner);
        ViewBag.Statuses = new SelectList(Enum.GetValues(typeof(CourseStatus)).Cast<CourseStatus>(), CourseStatus.Draft);
        return View(new CourseFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseFormViewModel model)
    {
        SetCommonViewData("Create a new course");
        ViewData["ButtonText"] = "Save Course";

        if (!ModelState.IsValid)
        {
            await LoadCategoriesDropdownAsync(model.CategoryId);
            ViewBag.Levels = new SelectList(Enum.GetValues(typeof(CourseLevel)).Cast<CourseLevel>(), model.Level);
            ViewBag.Statuses = new SelectList(Enum.GetValues(typeof(CourseStatus)).Cast<CourseStatus>(), model.Status);
            return View(model);
        }

        var response = await _apiService.PostAsync<CourseDto>("api/courses", new
        {
            title = model.Title,
            description = model.Description,
            price = model.Price,
            level = (int)model.Level,
            categoryId = model.CategoryId,
            status = (int)model.Status
        });

        if (!response.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось создать курс.");
            await LoadCategoriesDropdownAsync(model.CategoryId);
            ViewBag.Levels = new SelectList(Enum.GetValues(typeof(CourseLevel)).Cast<CourseLevel>(), model.Level);
            ViewBag.Statuses = new SelectList(Enum.GetValues(typeof(CourseStatus)).Cast<CourseStatus>(), model.Status);
            return View(model);
        }

        TempData["SuccessMessage"] = "Курс успешно создан.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        SetCommonViewData("Edit course");
        ViewData["ButtonText"] = "Update Course";

        var response = await _apiService.GetAsync<CourseDto>($"api/courses/{id}");
        if (!response.IsSuccess || response.Data is null)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Курс не найден.";
            return RedirectToAction(nameof(Index));
        }

        var course = response.Data;
        await LoadCategoriesDropdownAsync(course.CategoryId);
        ViewBag.Levels = new SelectList(Enum.GetValues(typeof(CourseLevel)).Cast<CourseLevel>(), course.Level);
        ViewBag.Statuses = new SelectList(Enum.GetValues(typeof(CourseStatus)).Cast<CourseStatus>(), course.Status);

        return View(new CourseFormViewModel
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            Price = course.Price,
            Level = course.Level,
            CategoryId = course.CategoryId,
            Status = course.Status
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, CourseFormViewModel model)
    {
        SetCommonViewData("Edit course");
        ViewData["ButtonText"] = "Update Course";

        if (!ModelState.IsValid)
        {
            await LoadCategoriesDropdownAsync(model.CategoryId);
            ViewBag.Levels = new SelectList(Enum.GetValues(typeof(CourseLevel)).Cast<CourseLevel>(), model.Level);
            ViewBag.Statuses = new SelectList(Enum.GetValues(typeof(CourseStatus)).Cast<CourseStatus>(), model.Status);
            return View(model);
        }

        var response = await _apiService.PutAsync<CourseDto>($"api/courses/{id}", new
        {
            title = model.Title,
            description = model.Description,
            price = model.Price,
            level = (int)model.Level,
            categoryId = model.CategoryId,
            status = (int)model.Status
        });

        if (!response.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось обновить курс.");
            await LoadCategoriesDropdownAsync(model.CategoryId);
            ViewBag.Levels = new SelectList(Enum.GetValues(typeof(CourseLevel)).Cast<CourseLevel>(), model.Level);
            ViewBag.Statuses = new SelectList(Enum.GetValues(typeof(CourseStatus)).Cast<CourseStatus>(), model.Status);
            return View(model);
        }

        TempData["SuccessMessage"] = "Курс успешно обновлён.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(Guid id)
    {
        SetCommonViewData("Course details");

        var response = await _apiService.GetAsync<CourseDto>($"api/courses/{id}");
        if (!response.IsSuccess || response.Data is null)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Курс не найден.";
            return RedirectToAction(nameof(Index));
        }

        return View(response.Data);
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        SetCommonViewData("Delete course");

        var response = await _apiService.GetAsync<CourseDto>($"api/courses/{id}");
        if (!response.IsSuccess || response.Data is null)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Курс не найден.";
            return RedirectToAction(nameof(Index));
        }

        return View(response.Data);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var response = await _apiService.DeleteAsync<object>($"api/courses/{id}");

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось удалить курс.";
        }
        else
        {
            TempData["SuccessMessage"] = "Курс успешно удалён.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(Guid id)
    {
        var response = await _apiService.PatchAsync<object>($"api/courses/{id}/publish");

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Статус публикации курса изменён." : (response.ErrorMessage ?? "Не удалось изменить статус публикации.");

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> UploadThumbnail(Guid id)
    {
        SetCommonViewData("Upload course thumbnail");

        var response = await _apiService.GetAsync<CourseDto>($"api/courses/{id}");
        if (!response.IsSuccess || response.Data is null)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Курс не найден.";
            return RedirectToAction(nameof(Index));
        }

        return View(response.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadThumbnail(Guid id, IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            TempData["ErrorMessage"] = "Выберите файл изображения.";
            return RedirectToAction(nameof(UploadThumbnail), new { id });
        }

        var response = await _apiService.PostFileAsync<object>($"api/courses/{id}/thumbnail", file);

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Обложка курса обновлена." : (response.ErrorMessage ?? "Не удалось загрузить обложку.");

        return RedirectToAction(nameof(Details), new { id });
    }
}
