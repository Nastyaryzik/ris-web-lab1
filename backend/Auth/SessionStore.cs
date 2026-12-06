namespace backend.Auth;

using System.Collections.Concurrent;

/// <summary>
/// Хранилище учебных сессий: случайный токен → id пользователя.
/// Живёт в памяти процесса: после рестарта API нужно войти заново
/// (ограничение записано в README). Токен уходит в HttpOnly cookie.
/// </summary>
public class SessionStore
{
    private readonly ConcurrentDictionary<string, int> _sessions = new();

    public string Create(int userId)
    {
        var token = Guid.NewGuid().ToString("N");
        _sessions[token] = userId;
        return token;
    }

    public int? GetUserId(string? token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return null;
        }
        return _sessions.TryGetValue(token, out var userId) ? userId : null;
    }

    public void Remove(string token)
    {
        _sessions.TryRemove(token, out _);
    }
}
