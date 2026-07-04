using System.Net.Http.Json;
using System.Text.Json;
using Application.Common;
using Application.DTOs.Ai;
using Application.DTOs.Settings;
using Domain.Constants;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Application.Interfaces;

namespace Infrastructure.Services;

/// <summary>
/// Calls the Groq API (https://console.groq.com/docs, OpenAI-compatible Chat Completions
/// endpoint at https://api.groq.com/openai/v1/chat/completions) with a system prompt tailored
/// to the caller's role, so Admin/Instructor/Student each get a purpose-built
/// assistant instead of one generic chatbot.
///
/// Get an API key at https://console.groq.com and put it in appsettings.json under
/// "Grok:ApiKey" (or — better — an environment variable / user-secret).
/// </summary>
public class AiAssistantService : IAiAssistantService
{
    private readonly HttpClient _http;
    private readonly GrokSettings _settings;
    private readonly ILogger<AiAssistantService> _logger;

    public AiAssistantService(
        IHttpClientFactory httpClientFactory,
        IOptions<GrokSettings> settings,
        ILogger<AiAssistantService> logger)
    {
        _http = httpClientFactory.CreateClient("GrokApi");
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<Result<AiChatResponseDto>> AskAsync(string role, string userFullName, AiChatRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiKey))
        {
            _logger.LogWarning("Groq API key is not configured");
            return Result<AiChatResponseDto>.Fail(
                "AI assistant is not configured yet. Ask the system administrator to set the Groq API key (https://console.groq.com).",
                ErrorType.Validation);
        }

        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return Result<AiChatResponseDto>.Fail("Message cannot be empty.", ErrorType.Validation);
        }

        var systemPrompt = BuildSystemPrompt(role, userFullName);

        // Keep only the last few turns so requests stay small/cheap.
        var trimmedHistory = request.History.TakeLast(20).ToList();

        var messages = new List<object>
        {
            new { role = "system", content = systemPrompt }
        };

        messages.AddRange(trimmedHistory.Select(m => (object)new
        {
            role = m.Role == "assistant" ? "assistant" : "user",
            content = m.Content
        }));

        messages.Add(new { role = "user", content = request.Message });

        var payload = new
        {
            model = _settings.Model,
            messages,
            max_tokens = _settings.MaxTokens
        };

        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, "chat/completions")
            {
                Content = JsonContent.Create(payload)
            };
            req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _settings.ApiKey);

            var response = await _http.SendAsync(req);
            var raw = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Groq API error {Status}: {Body}", response.StatusCode, raw);

                var hint = response.StatusCode switch
                {
                    System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden
                        => "Check that the Groq API key in appsettings.json is correct.",
                    System.Net.HttpStatusCode.NotFound
                        => "The configured model name may be wrong or no longer available — see https://console.groq.com/docs/models.",
                    System.Net.HttpStatusCode.TooManyRequests
                        => "Rate limit reached — please wait a moment and try again.",
                    _ => "Please try again in a moment."
                };

                return Result<AiChatResponseDto>.Fail(
                    $"The AI assistant returned an error ({(int)response.StatusCode}). {hint}",
                    ErrorType.Internal);
            }

            using var doc = JsonDocument.Parse(raw);

            var reply = "";
            if (doc.RootElement.TryGetProperty("choices", out var choices) &&
                choices.ValueKind == JsonValueKind.Array)
            {
                var first = choices.EnumerateArray().FirstOrDefault();
                if (first.ValueKind == JsonValueKind.Object &&
                    first.TryGetProperty("message", out var message) &&
                    message.TryGetProperty("content", out var contentEl))
                {
                    reply = contentEl.GetString() ?? "";
                }
            }

            if (string.IsNullOrWhiteSpace(reply))
            {
                _logger.LogWarning("Groq API returned no usable text. Body: {Body}", raw);
                return Result<AiChatResponseDto>.Fail(
                    "The AI assistant did not return a response. Please rephrase and try again.",
                    ErrorType.Internal);
            }

            return Result<AiChatResponseDto>.Ok(new AiChatResponseDto { Reply = reply.Trim() });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to call Groq API");
            return Result<AiChatResponseDto>.Fail(
                "Could not reach the AI assistant. Please try again.",
                ErrorType.Internal);
        }
    }

    /// <summary>Each role gets a different "job description" for the assistant, but it can also answer general questions.</summary>
    private static string BuildSystemPrompt(string role, string userFullName) => role switch
    {
        UserRoles.Admin =>
            $"You are the AI assistant built into the Admin Panel of an online courses platform. " +
            $"You are helping {userFullName}, who is an Administrator. " +
            "You can help with admin tasks: interpreting platform statistics (courses, students, instructors, enrollments), " +
            "drafting announcements or policy text, suggesting how to moderate or organize courses/categories, " +
            "writing user-facing messages, and general admin workflow questions. " +
            "You can also freely answer general questions on any other topic the user asks about — act as a helpful " +
            "general-purpose assistant in those cases too. " +
            "Be concise and practical. You cannot directly modify data — only the admin can act on your suggestions " +
            "through the Admin Panel UI.",

        UserRoles.Instructor =>
            $"You are the AI assistant built into the Instructor dashboard of an online courses platform. " +
            $"You are helping {userFullName}, who is an Instructor creating and managing their own courses. " +
            "You can help with: writing compelling course titles and descriptions, structuring a curriculum/lesson plan, " +
            "suggesting pricing or level (Beginner/Intermediate/Advanced), brainstorming lesson ideas, and tips for " +
            "improving course completion rates and ratings. You can also freely answer general questions on any other " +
            "topic the user asks about — act as a helpful general-purpose assistant in those cases too. " +
            "Be encouraging, concrete, and concise. You cannot create or publish courses yourself — the instructor " +
            "does that through the dashboard.",

        _ =>
            $"You are the AI assistant built into the Student dashboard of an online courses platform. " +
            $"You are helping {userFullName}, who is a Student. " +
            "You can help with: explaining concepts they're studying, study planning and motivation, recommending what " +
            "kind of course to look for next based on their goals, and answering general learning questions. You can " +
            "also freely answer general questions on any other topic the user asks about — act as a helpful " +
            "general-purpose assistant in those cases too. Be friendly, encouraging and concise. You cannot enroll " +
            "them in courses yourself — they do that from the course catalog on their dashboard."
    };
}