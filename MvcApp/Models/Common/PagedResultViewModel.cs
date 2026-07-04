namespace MvcApp.Models.Common;

/// <summary>
/// Mirrors the shape of Application.Common.PagedResult&lt;T&gt; returned by the backend
/// for paginated endpoints (e.g. GET /api/courses, GET /api/enrollments).
/// </summary>
public class PagedResultViewModel<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

    public int TotalPages => PageSize <= 0 ? 1 : (int)Math.Ceiling((double)TotalCount / PageSize);
}
