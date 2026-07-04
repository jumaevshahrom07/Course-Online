namespace Application.DTOs.Ai;

public class AiChatMessageDto
{
    /// <summary>"user" or "assistant" — mirrors chat-completion roles, excludes "system".</summary>
    public string Role { get; set; } = "user";
    public string Content { get; set; } = string.Empty;
}

public class AiChatRequestDto
{
    public string Message { get; set; } = string.Empty;

    /// <summary>Short rolling history so the assistant keeps context (kept small client-side).</summary>
    public List<AiChatMessageDto> History { get; set; } = new();
}

public class AiChatResponseDto
{
    public string Reply { get; set; } = string.Empty;
}
