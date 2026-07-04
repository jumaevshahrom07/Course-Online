namespace Application.DTOs.Settings;

/// <summary>
/// Configuration for the role-aware AI assistant (xAI Grok API).
/// Bind from appsettings.json "Grok" section; ApiKey should be supplied via
/// environment variable / user-secrets in real deployments, never committed.
/// Get an API key at https://console.x.ai (Grok / xAI API keys page).
/// Docs: https://docs.x.ai
/// </summary>
public class GrokSettings
{
    public string ApiKey { get; set; } = "";

    /// <summary>
    /// Groq model id, e.g. "llama-3.3-70b-versatile" or "llama-3.1-8b-instant".
    /// See https://console.groq.com/docs/models for the current list — model
    /// availability/names can change over time.
    /// </summary>
    public string Model { get; set; } = "llama-3.3-70b-versatile";

    public int MaxTokens { get; set; } = 512;
}
