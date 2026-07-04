namespace Application.DTOs.AuditLogDto;

public class GetAuditLogEntryDto
{
    public Guid Id { get; set; }
    public DateTime Timestamp { get; set; }
    public string ActorUserId { get; set; } = string.Empty;
    public string ActorName { get; set; } = string.Empty;
    public string ActorRole { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? EntityType { get; set; }
    public string? EntityId { get; set; }
    public string Description { get; set; } = string.Empty;
}
