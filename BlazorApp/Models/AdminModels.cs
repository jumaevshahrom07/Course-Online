namespace BlazorApp.Models;

public class AuditLogEntryDto
{
    public Guid Id { get; set; }
    public DateTime Timestamp { get; set; }
    public string ActorName { get; set; } = string.Empty;
    public string ActorRole { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class FeatureFlagDto
{
    public string Key { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public string? Description { get; set; }
}
