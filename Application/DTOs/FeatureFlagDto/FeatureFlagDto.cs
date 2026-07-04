namespace Application.DTOs.FeatureFlagDto;

public class FeatureFlagDto
{
    public string Key { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public string? Description { get; set; }
    public DateTime UpdatedAt { get; set; }
}
