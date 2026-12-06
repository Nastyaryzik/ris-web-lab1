namespace backend.Auth;

using backend.Data;
using backend.Models;

/// <summary>
/// Middleware аутентификации: читает cookie slotSession, находит пользователя
/// и кладёт его в HttpContext.Items. Личность установлена — дальше
/// контроллеры и сервис проверяют права (403) по роли и владельцу слота.
/// </summary>
public class CurrentUserMiddleware
{
    private readonly RequestDelegate _next;

    public CurrentUserMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, SessionStore sessions, AppDbContext db)
    {
        var token = context.Request.Cookies[HttpContextExtensions.CookieName];
        var userId = sessions.GetUserId(token);
        if (userId is not null)
        {
            var user = await db.Users.FindAsync(userId);
            if (user is not null)
            {
                context.Items[HttpContextExtensions.UserItemKey] = user;
            }
        }

        await _next(context);
    }
}
