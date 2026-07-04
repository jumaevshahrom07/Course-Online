using Microsoft.AspNetCore.Mvc;
using MvcApp.Filters;
using MvcApp.Models.FeatureFlag;
using MvcApp.Services;

namespace MvcApp.Controllers;

[JwtSessionAuthorize(Roles = new[] { "SuperAdmin" })]
public class FeatureFlagsController : Controller
{
    private readonly IApiService _apiService;

    // Known flags always shown even if not yet in the database, so
    // SuperAdmin sees the full switchboard on first visit instead of an
    // empty page. maintenance-mode is special-cased by the WebApi middleware.
    private static readonly (string Key, string Description)[] KnownFlags =
    [
        ("maintenance-mode", "Показывать всем, кроме SuperAdmin, страницу техобслуживания"),
        ("new-leaderboard-algorithm", "Демо-флаг — переключается и сохраняется, но пока ни на что не влияет (нет второго алгоритма расчёта, который бы он включал)"),
    ];

    public FeatureFlagsController(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Feature Flags";
        ViewData["ActiveMenu"] = "FeatureFlags";
        ViewData["PageDescription"] = "Включение фич и maintenance mode без деплоя";

        var response = await _apiService.GetAsync<List<FeatureFlagDto>>("api/feature-flags");
        var flags = response.Data ?? new List<FeatureFlagDto>();

        // Merge in known flags that don't exist in the DB yet (default: off).
        foreach (var known in KnownFlags)
        {
            if (!flags.Any(f => f.Key == known.Key))
            {
                flags.Add(new FeatureFlagDto { Key = known.Key, IsEnabled = false, Description = known.Description });
            }
        }

        return View(flags.OrderBy(f => f.Key).ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(string key, bool isEnabled, string? description)
    {
        var response = await _apiService.PutAsync<FeatureFlagDto>($"api/feature-flags/{key}", new
        {
            isEnabled,
            description
        });

        TempData[response.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            response.IsSuccess ? $"'{key}' обновлён." : (response.ErrorMessage ?? "Не удалось обновить флаг.");

        return RedirectToAction(nameof(Index));
    }
}
