using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MvcApp.Filters;
using MvcApp.Models.Common;
using MvcApp.Models.Course;
using MvcApp.Models.Lesson;
using MvcApp.Services;

namespace MvcApp.Controllers;

[JwtSessionAuthorize]
public class LessonsController : Controller
{
    private readonly IApiService _apiService;
    private readonly string _backendBaseUrl;

    public LessonsController(IApiService apiService, IConfiguration configuration)
    {
        _apiService = apiService;
        _backendBaseUrl = (configuration["BackendApi:BaseUrl"] ?? "").TrimEnd('/');
    }

    private string? BuildVideoFileUrl(string? videoFilePath) =>
        string.IsNullOrWhiteSpace(videoFilePath) ? null : $"{_backendBaseUrl}{videoFilePath}";

    private void SetCommonViewData(string description = "Manage lessons per course")
    {
        ViewData["Title"] = "Lessons";
        ViewData["ActiveMenu"] = "Lessons";
        ViewData["PageDescription"] = description;
    }

    private async Task<List<CourseDto>> GetAllCoursesAsync()
    {
        var response = await _apiService.GetAsync<PagedResultViewModel<CourseDto>>("api/courses?page=1&pageSize=500");
        return response.Data?.Items ?? new List<CourseDto>();
    }

    private async Task LoadCoursesDropdownAsync(Guid? selectedId, List<CourseDto>? courses = null)
    {
        courses ??= await GetAllCoursesAsync();
        ViewBag.Courses = new SelectList(courses, "Id", "Title", selectedId);
    }

    // GET /Lessons?courseId=...  - the backend only exposes lessons nested under a course,
    // so when no course is selected we aggregate lessons across all courses.
    public async Task<IActionResult> Index(Guid? courseId)
    {
        SetCommonViewData();

        var courses = await GetAllCoursesAsync();
        var lessons = new List<LessonDto>();

        if (courseId.HasValue)
        {
            var course = courses.FirstOrDefault(c => c.Id == courseId);
            var response = await _apiService.GetAsync<List<LessonDto>>($"api/courses/{courseId}/lessons");
            if (response.IsSuccess && response.Data is not null)
            {
                foreach (var lesson in response.Data)
                {
                    lesson.CourseTitle = course?.Title ?? "—";
                    lessons.Add(lesson);
                }
            }
            else if (!response.IsSuccess)
            {
                TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось загрузить уроки.";
            }
        }
        else
        {
            foreach (var course in courses)
            {
                var response = await _apiService.GetAsync<List<LessonDto>>($"api/courses/{course.Id}/lessons");
                if (response.IsSuccess && response.Data is not null)
                {
                    foreach (var lesson in response.Data)
                    {
                        lesson.CourseTitle = course.Title;
                        lessons.Add(lesson);
                    }
                }
            }
        }

        lessons = lessons.OrderBy(l => l.CourseTitle).ThenBy(l => l.Order).ToList();

        await LoadCoursesDropdownAsync(courseId, courses);
        ViewBag.CourseId = courseId;

        return View(lessons);
    }

    public async Task<IActionResult> Create(Guid? courseId)
    {
        SetCommonViewData("Create a new lesson");
        ViewData["ButtonText"] = "Save Lesson";
        await LoadCoursesDropdownAsync(courseId);
        return View(new LessonFormViewModel { CourseId = courseId ?? Guid.Empty });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LessonFormViewModel model)
    {
        SetCommonViewData("Create a new lesson");
        ViewData["ButtonText"] = "Save Lesson";

        if (model.CourseId == Guid.Empty)
        {
            ModelState.AddModelError(nameof(model.CourseId), "Course is required");
        }

        if (!ModelState.IsValid)
        {
            await LoadCoursesDropdownAsync(model.CourseId);
            return View(model);
        }

        var response = await _apiService.PostAsync<LessonDto>($"api/courses/{model.CourseId}/lessons", new
        {
            title = model.Title,
            content = model.Content,
            order = model.Order,
            durationMinutes = model.DurationMinutes,
            videoUrl = model.VideoUrl
        });

        if (!response.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось создать урок.");
            await LoadCoursesDropdownAsync(model.CourseId);
            return View(model);
        }

        TempData["SuccessMessage"] = "Урок успешно создан.";
        return RedirectToAction(nameof(Index), new { courseId = model.CourseId });
    }

    public async Task<IActionResult> Edit(Guid id, Guid courseId)
    {
        SetCommonViewData("Edit lesson");
        ViewData["ButtonText"] = "Update Lesson";

        var response = await _apiService.GetAsync<LessonDto>($"api/courses/{courseId}/lessons/{id}");
        if (!response.IsSuccess || response.Data is null)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Урок не найден.";
            return RedirectToAction(nameof(Index));
        }

        await LoadCoursesDropdownAsync(courseId);

        var lesson = response.Data;
        return View(new LessonFormViewModel
        {
            Id = lesson.Id,
            CourseId = courseId,
            Title = lesson.Title,
            Content = lesson.Content,
            Order = lesson.Order,
            DurationMinutes = lesson.DurationMinutes,
            VideoUrl = lesson.VideoUrl
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, LessonFormViewModel model)
    {
        SetCommonViewData("Edit lesson");
        ViewData["ButtonText"] = "Update Lesson";

        if (!ModelState.IsValid)
        {
            await LoadCoursesDropdownAsync(model.CourseId);
            return View(model);
        }

        var response = await _apiService.PutAsync<LessonDto>($"api/courses/{model.CourseId}/lessons/{id}", new
        {
            title = model.Title,
            content = model.Content,
            order = model.Order,
            durationMinutes = model.DurationMinutes,
            videoUrl = model.VideoUrl
        });

        if (!response.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось обновить урок.");
            await LoadCoursesDropdownAsync(model.CourseId);
            return View(model);
        }

        TempData["SuccessMessage"] = "Урок успешно обновлён.";
        return RedirectToAction(nameof(Index), new { courseId = model.CourseId });
    }

    public async Task<IActionResult> Details(Guid id, Guid courseId)
    {
        SetCommonViewData("Lesson details");

        var response = await _apiService.GetAsync<LessonDto>($"api/courses/{courseId}/lessons/{id}");
        if (!response.IsSuccess || response.Data is null)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Урок не найден.";
            return RedirectToAction(nameof(Index));
        }

        var courseResponse = await _apiService.GetAsync<CourseDto>($"api/courses/{courseId}");
        response.Data.CourseTitle = courseResponse.Data?.Title ?? "—";
        response.Data.CourseId = courseId;
        response.Data.VideoFileUrl = BuildVideoFileUrl(response.Data.VideoFilePath);

        return View(response.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadVideo(Guid id, Guid courseId, IFormFile? videoFile)
    {
        if (videoFile is null || videoFile.Length == 0)
        {
            TempData["ErrorMessage"] = "Выберите видеофайл.";
            return RedirectToAction(nameof(Details), new { id, courseId });
        }

        var response = await _apiService.PostFileAsync<object>($"api/lessons/{id}/video/upload", videoFile, "file");

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Видео загружено." : (response.ErrorMessage ?? "Не удалось загрузить видео (проверьте формат и размер — до 500 МБ).");

        return RedirectToAction(nameof(Details), new { id, courseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteVideo(Guid id, Guid courseId)
    {
        var response = await _apiService.DeleteAsync<object>($"api/lessons/{id}/video");

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Видео удалено." : (response.ErrorMessage ?? "Не удалось удалить видео.");

        return RedirectToAction(nameof(Details), new { id, courseId });
    }

    public async Task<IActionResult> Delete(Guid id, Guid courseId)
    {
        SetCommonViewData("Delete lesson");

        var response = await _apiService.GetAsync<LessonDto>($"api/courses/{courseId}/lessons/{id}");
        if (!response.IsSuccess || response.Data is null)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Урок не найден.";
            return RedirectToAction(nameof(Index));
        }

        var courseResponse = await _apiService.GetAsync<CourseDto>($"api/courses/{courseId}");
        response.Data.CourseTitle = courseResponse.Data?.Title ?? "—";
        response.Data.CourseId = courseId;

        return View(response.Data);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id, Guid courseId)
    {
        var response = await _apiService.DeleteAsync<object>($"api/courses/{courseId}/lessons/{id}");

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Урок успешно удалён." : (response.ErrorMessage ?? "Не удалось удалить урок.");

        return RedirectToAction(nameof(Index), new { courseId });
    }

    // Called via fetch() from the YouTube player on the Details page while a student
    // is watching. Just proxies to the API — the actual "did they really watch it"
    // check happens server-side there.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReportProgress(Guid id, Guid courseId, [FromBody] LessonProgressRequest request)
    {
        var response = await _apiService.PostAsync<LessonDto>($"api/courses/{courseId}/lessons/{id}/progress", new
        {
            watchedSeconds = request.WatchedSeconds,
            isCompleted = request.IsCompleted
        });

        if (!response.IsSuccess)
        {
            return BadRequest(response.ErrorMessage ?? "Не удалось сохранить прогресс.");
        }

        return Ok(new { isCompleted = response.Data?.IsCompleted ?? false });
    }
}

public class LessonProgressRequest
{
    public int WatchedSeconds { get; set; }
    public bool IsCompleted { get; set; }
}
