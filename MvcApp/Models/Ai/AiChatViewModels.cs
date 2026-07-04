namespace MvcApp.Models.Ai;

public class AiChatMessageViewModel
{
    public string Role { get; set; } = "user";
    public string Content { get; set; } = string.Empty;
}

public class AiChatRequestViewModel
{
    public string Message { get; set; } = string.Empty;
    public List<AiChatMessageViewModel> History { get; set; } = new();
}

public class AiChatResponseViewModel
{
    public string Reply { get; set; } = string.Empty;
}
