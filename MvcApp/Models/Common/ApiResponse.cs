namespace MvcApp.Models.Common;

/// <summary>
/// Result of a call made through IApiService to the backend Web API.
/// The backend already implements the Result Pattern internally; on success it returns
/// the raw payload, and on failure it returns the error message as plain text/JSON string.
/// This class normalizes both cases for easy consumption in MVC controllers and views.
/// </summary>
public class ApiResponse<T>
{
    public bool IsSuccess { get; set; }
    public int StatusCode { get; set; }
    public T? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public List<string> Errors { get; set; } = new();
}
