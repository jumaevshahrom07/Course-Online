using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

// Simple key/value toggle table (design spec 2.1). The key "maintenance-mode"
// is reserved/special-cased by MaintenanceModeMiddleware — everything else is
// just a flag SuperAdmin can flip without a deploy.
public class FeatureFlag
{
    [Key]
    [MaxLength(80)]
    public string Key { get; set; } = string.Empty;

    public bool IsEnabled { get; set; }

    [MaxLength(300)]
    public string? Description { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
