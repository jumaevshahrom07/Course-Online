using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using BlazorApp.Models;

namespace BlazorApp.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _client;
    private readonly BlazorAuthState _authState;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public ApiService(IHttpClientFactory httpClientFactory, BlazorAuthState authState)
    {
        _client = httpClientFactory.CreateClient("BackendApi");
        _authState = authState;
    }

    private void AttachToken(HttpRequestMessage request)
    {
        if (!string.IsNullOrEmpty(_authState.Token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _authState.Token);
        }
    }

    public async Task<ApiResponse<T?>> GetAsync<T>(string url)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        AttachToken(request);
        return await SendAsync<T>(request);
    }

    public async Task<ApiResponse<T?>> PostAsync<T>(string url, object? body)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = ToJsonContent(body) };
        AttachToken(request);
        return await SendAsync<T>(request);
    }

    public async Task<ApiResponse<T?>> PutAsync<T>(string url, object? body)
    {
        var request = new HttpRequestMessage(HttpMethod.Put, url) { Content = ToJsonContent(body) };
        AttachToken(request);
        return await SendAsync<T>(request);
    }

    public async Task<ApiResponse<T?>> PatchAsync<T>(string url, object? body = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Patch, url)
        {
            Content = body is null ? null : ToJsonContent(body)
        };
        AttachToken(request);
        return await SendAsync<T>(request);
    }

    public async Task<ApiResponse<T?>> DeleteAsync<T>(string url)
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, url);
        AttachToken(request);
        return await SendAsync<T>(request);
    }

    private static StringContent ToJsonContent(object? body)
    {
        var json = JsonSerializer.Serialize(body ?? new { }, JsonOptions);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    private async Task<ApiResponse<T?>> SendAsync<T>(HttpRequestMessage request)
    {
        try
        {
            var response = await _client.SendAsync(request);
            var rawContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                T? data = default;
                if (!string.IsNullOrWhiteSpace(rawContent))
                {
                    try
                    {
                        data = JsonSerializer.Deserialize<T>(rawContent, JsonOptions);
                    }
                    catch (JsonException)
                    {
                        // Backend returned a plain string where T isn't string.
                    }
                }

                return new ApiResponse<T?> { IsSuccess = true, StatusCode = (int)response.StatusCode, Data = data };
            }

            if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                const string tooManyMessage = "Слишком много попыток. Подождите минуту и попробуйте снова.";
                return new ApiResponse<T?>
                {
                    IsSuccess = false,
                    StatusCode = (int)response.StatusCode,
                    ErrorMessage = tooManyMessage,
                    Errors = new List<string> { tooManyMessage }
                };
            }

            var (message, errors) = ParseError(rawContent);
            return new ApiResponse<T?>
            {
                IsSuccess = false,
                StatusCode = (int)response.StatusCode,
                ErrorMessage = message,
                Errors = errors
            };
        }
        catch (HttpRequestException ex)
        {
            return new ApiResponse<T?>
            {
                IsSuccess = false,
                StatusCode = 0,
                ErrorMessage = "Не удалось соединиться с backend API. Проверьте, что Web API запущен. " + ex.Message
            };
        }
    }

    private static (string message, List<string> errors) ParseError(string rawContent)
    {
        if (string.IsNullOrWhiteSpace(rawContent))
        {
            return ("Произошла ошибка при обращении к серверу.", new List<string>());
        }

        try
        {
            using var doc = JsonDocument.Parse(rawContent);
            if (doc.RootElement.ValueKind == JsonValueKind.String)
            {
                var msg = doc.RootElement.GetString() ?? rawContent;
                return (msg, new List<string> { msg });
            }

            if (doc.RootElement.ValueKind == JsonValueKind.Array)
            {
                var list = doc.RootElement.EnumerateArray().Select(e => e.ToString()).ToList();
                return (string.Join("; ", list), list);
            }

            if (doc.RootElement.ValueKind == JsonValueKind.Object)
            {
                if (doc.RootElement.TryGetProperty("message", out var msgProp) ||
                    doc.RootElement.TryGetProperty("Message", out msgProp) ||
                    doc.RootElement.TryGetProperty("error", out msgProp) ||
                    doc.RootElement.TryGetProperty("Error", out msgProp))
                {
                    var msg = msgProp.GetString() ?? rawContent;
                    return (msg, new List<string> { msg });
                }

                return (rawContent, new List<string> { rawContent });
            }
        }
        catch (JsonException)
        {
            // Not JSON at all.
        }

        return (rawContent, new List<string> { rawContent });
    }
}
