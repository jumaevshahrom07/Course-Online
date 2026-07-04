using MvcApp.Models.Common;

namespace MvcApp.Services;

/// <summary>
/// MVC controllers NEVER call the database. They call the backend Web API through this
/// single service, using HttpClient and attaching the JWT Bearer token stored in Session.
/// </summary>
public interface IApiService
{
    Task<ApiResponse<T?>> GetAsync<T>(string url);
    Task<ApiResponse<T?>> PostAsync<T>(string url, object? body);
    Task<ApiResponse<T?>> PutAsync<T>(string url, object? body);
    Task<ApiResponse<T?>> PatchAsync<T>(string url, object? body = null);
    Task<ApiResponse<T?>> DeleteAsync<T>(string url);
    Task<ApiResponse<T?>> PostFileAsync<T>(string url, IFormFile file, string fileFieldName = "file");
}
