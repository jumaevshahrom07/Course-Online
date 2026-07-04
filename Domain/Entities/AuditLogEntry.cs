using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

// One row per sensitive action — role changes, deletions, settings changes.
// Deliberately written explicitly at the call site (in the relevant service
// methods) rather than via a generic SaveChanges interceptor: an interceptor
// would catch every entity change automatically, but that means logging noise
// (e.g. every LessonProgress update) unless carefully filtered, and getting
// that filter right without a compiler to check it is a real risk. Explicit
// calls are more code, but each one is obviously correct on read.
public class AuditLogEntry
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [Required]
    public string ActorUserId { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string ActorName { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string ActorRole { get; set; } = string.Empty;

    // Short machine-readable action key, e.g. "RoleChanged", "UserDeleted",
    // "CourseDeleted", "SettingsChanged" — lets the UI filter/group later.
    [Required, MaxLength(60)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(60)]
    public string? EntityType { get; set; }

    [MaxLength(100)]
    public string? EntityId { get; set; }

    // Ready-to-render human summary, e.g. "Admin X changed Role of Y: Instructor -> Admin"
    // (matches the exact format requested in the design spec) — computed once
    // at write time rather than reconstructed from OldValue/NewValue on every read.
    [Required, MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? OldValue { get; set; }

    [MaxLength(200)]
    public string? NewValue { get; set; }
}
