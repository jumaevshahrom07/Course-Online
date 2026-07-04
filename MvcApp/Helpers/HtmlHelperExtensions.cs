using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MvcApp.Helpers;

public static class HtmlHelperExtensions
{
    /// <summary>
    /// The backend stores file paths (e.g. course thumbnails) as relative paths like
    /// "/uploads/thumbnails/x.jpg". Since MVC and the Web API run on different ports,
    /// this resolves them into an absolute URL pointing at the backend host.
    /// </summary>
    public static string BackendUrl(this IHtmlHelper html, string? path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return string.Empty;
        }

        if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return path;
        }

        var configuration = html.ViewContext.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
        var baseUrl = (configuration["BackendApi:BaseUrl"] ?? string.Empty).TrimEnd('/');

        return baseUrl + path;
    }
}
