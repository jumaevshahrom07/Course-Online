using Domain.Entities;

namespace Application.Interfaces;

public interface IJwtTokenService
{
    // impersonatedByUserId: when set, embeds an "ImpersonatedBy" claim in the
    // token so the frontend can show the "Вы вошли как X (impersonation)"
    // banner and know to route "back to my account" correctly.
    Task<string> GenerateToken(User user, string? impersonatedByUserId = null);
}