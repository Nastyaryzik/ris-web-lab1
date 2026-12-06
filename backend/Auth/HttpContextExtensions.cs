namespace backend.Auth;

using backend.Models;

/// <summary>
/// Учебный выбор ЛР11: вход по cookie (не JWT).
/// Cookie HttpOnly, SameSite=Lax, имя slotSession.
/// Для localhost:5173 → localhost:5000 это один site (разные порты),
/// поэтому cookie отправляется с fetch credentials: 'include'.
/// </summary>
public static class HttpContextExtensions
{
    public const string CookieName = "slotSession";
    public const string UserItemKey = "CurrentUser";

    public static AppUser? GetUser(this HttpContext context)
    {
        return context.Items.TryGetValue(UserItemKey, out var value) ? value as AppUser : null;
    }
}
