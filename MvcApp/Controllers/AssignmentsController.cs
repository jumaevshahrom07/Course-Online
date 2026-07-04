using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MvcApp.Filters;
using MvcApp.Models.Assignment;
using MvcApp.Models.Common;
using MvcApp.Models.Course;
using MvcApp.Models.Lesson;
using MvcApp.Services;

namespace MvcApp.Controllers;

// Course-scoped, same pattern as LessonsController — the backend only
// exposes assignments nested under a course (api/courses/{id}/assignments).
[JwtSessionAuthorize(Roles = new[] { "SuperAdmin", "Admin", "Instructor" })]
public class AssignmentsController : Controller
{
    private readonly IApiService _apiService;

    public AssignmentsController(IApiService apiService)
    {
        _apiService = apiService;
    }

    private void SetCommonViewData(string description = "Задания по курсу — создание, сдачи, оценки")
    {
        ViewData["Title"] = "Assignments";
        ViewData["ActiveMenu"] = "Assignments";
        ViewData["PageDescription"] = description;
    }

    private async Task<CourseDto?> GetCourseAsync(Guid courseId)
    {
        var response = await _apiService.GetAsync<CourseDto>($"api/courses/{courseId}");
        return response.Data;
    }

    // GET /Assignments?courseId=... — list of assignments for one course,
    // with a compact create form at the top (Instructor Hub style: don't make
    // instructors leave the page to add a new assignment).
    public async Task<IActionResult> Index(Guid courseId)
    {
        SetCommonViewData();

        var course = await GetCourseAsync(courseId);
        ViewBag.Course = course;

        var response = await _apiService.GetAsync<List<AssignmentDto>>($"api/courses/{courseId}/assignments");
        var assignments = response.IsSuccess && response.Data is not null
            ? response.Data
            : new List<AssignmentDto>();

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось загрузить задания.";
        }

        var lessonsResponse = await _apiService.GetAsync<List<LessonDto>>($"api/courses/{courseId}/lessons");
        ViewBag.Lessons = new SelectList(lessonsResponse.Data ?? new List<LessonDto>(), "Id", "Title");

        return View(assignments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateAssignmentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Проверьте поля формы.";
            return RedirectToAction(nameof(Index), new { courseId = model.CourseId });
        }

        var response = await _apiService.PostAsync<AssignmentDto>($"api/courses/{model.CourseId}/assignments", new
        {
            title = model.Title,
            description = model.Description,
            dueDate = model.DueDate,
            maxScore = model.MaxScore,
            lessonId = model.LessonId,
            publish = model.Publish
        });

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Задание создано." : (response.ErrorMessage ?? "Не удалось создать задание.");

        return RedirectToAction(nameof(Index), new { courseId = model.CourseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid courseId, Guid assignmentId)
    {
        var response = await _apiService.DeleteAsync<object>($"api/courses/{courseId}/assignments/{assignmentId}");
        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Задание удалено." : (response.ErrorMessage ?? "Не удалось удалить задание.");
        return RedirectToAction(nameof(Index), new { courseId });
    }

    // Grading view — every enrolled student, submitted or not (heatmap-style roster).
    public async Task<IActionResult> Submissions(Guid courseId, Guid assignmentId)
    {
        SetCommonViewData("Сдачи и оценки по заданию");

        var course = await GetCourseAsync(courseId);
        ViewBag.Course = course;
        ViewBag.CourseId = courseId;
        ViewBag.AssignmentId = assignmentId;

        var assignmentsResponse = await _apiService.GetAsync<List<AssignmentDto>>($"api/courses/{courseId}/assignments");
        ViewBag.Assignment = assignmentsResponse.Data?.FirstOrDefault(a => a.Id == assignmentId);

        var response = await _apiService.GetAsync<List<SubmissionDto>>($"api/courses/{courseId}/assignments/{assignmentId}/submissions");
        var submissions = response.IsSuccess && response.Data is not null
            ? response.Data
            : new List<SubmissionDto>();

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось загрузить сдачи.";
        }

        return View(submissions);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Grade(GradeSubmissionViewModel model)
    {
        var response = await _apiService.PostAsync<SubmissionDto>(
            $"api/courses/{model.CourseId}/assignments/{model.AssignmentId}/grade/{model.StudentId}",
            new { score = model.Score, feedback = model.Feedback });

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? "Оценка сохранена." : (response.ErrorMessage ?? "Не удалось сохранить оценку.");

        return RedirectToAction(nameof(Submissions), new { courseId = model.CourseId, assignmentId = model.AssignmentId });
    }
}
