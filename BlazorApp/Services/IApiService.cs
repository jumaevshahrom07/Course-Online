using BlazorApp.Models;

namespace BlazorApp.Services;

/// <summary>
/// Blazor components never call the database or generate their own HTTP
/// requests — they go through this single service, same reasoning as
/// MvcApp's IApiService (WebApi is the one shared backend for both frontends).
/// </summary>
public interface IApiService
{
    Task<ApiResponse<T?>> GetAsync<T>(string url);
    Task<ApiResponse<T?>> PostAsync<T>(string url, object? body);
    Task<ApiResponse<T?>> PutAsync<T>(string url, object? body);
    Task<ApiResponse<T?>> PatchAsync<T>(string url, object? body = null);
    Task<ApiResponse<T?>> DeleteAsync<T>(string url);
}
