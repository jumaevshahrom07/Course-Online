using Application.Common;
using Application.DTOs.Ai;

namespace Application.Interfaces;

/// <summary>
/// Role-aware AI assistant. Each role (Admin / Instructor / Student) gets a different
/// system prompt so the same endpoint behaves like a different specialised helper
/// depending on who is asking.
/// </summary>
public interface IAiAssistantService
{
    Task<Result<AiChatResponseDto>> AskAsync(string role, string userFullName, AiChatRequestDto request);
}
