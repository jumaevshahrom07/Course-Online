namespace BlazorApp.Services;

// Blazor Server keeps one long-lived SignalR circuit per browser tab instead
// of per-request HTTP like MVC, so there's no ASP.NET Session to stash the
// JWT in the same way MvcApp does. A Scoped service is the direct
// equivalent here — DI creates one instance per circuit, it lives for the
// whole session, and disappears when the tab closes/reconnects fails.
// Not persisted across a real page reload (F5) on purpose for a first cut —
// see LoginRedirect in AppLayout for how that's handled gracefully.
public class BlazorAuthState
{
    public string? Token { get; private set; }
    public string? UserId { get; private set; }
    public string? FullName { get; private set; }
    public string? Email { get; private set; }
    public string? Role { get; private set; }
    public string? AvatarPath { get; private set; }

    public bool IsAuthenticated => !string.IsNullOrEmpty(Token);

    public event Action? Changed;

    public void SignIn(string token, string userId, string fullName, string email, string role, string? avatarPath)
    {
        Token = token;
        UserId = userId;
        FullName = fullName;
        Email = email;
        Role = role;
        AvatarPath = avatarPath;
        Changed?.Invoke();
    }

    public void UpdateProfile(string fullName)
    {
        FullName = fullName;
        Changed?.Invoke();
    }

    public void SignOut()
    {
        Token = null;
        UserId = null;
        FullName = null;
        Email = null;
        Role = null;
        AvatarPath = null;
        Changed?.Invoke();
    }
}
