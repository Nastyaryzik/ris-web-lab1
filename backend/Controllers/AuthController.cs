namespace backend.Controllers;

using backend.Auth;
using backend.Data;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

/// <summary>
/// Вход и выход ЛР11. Пароли проверяются PasswordHasher из ASP.NET Identity
/// (PBKDF2 с солью); в БД лежит только hash, не пароль.
/// Успешный вход выдаёт HttpOnly cookie со случайным токеном сессии.
/// </summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly SessionStore _sessions;
    private readonly PasswordHasher<AppUser> _hasher;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AppDbContext db, SessionStore sessions, PasswordHasher<AppUser> hasher, ILogger<AuthController> logger)
    {
        _db = db;
        _sessions = sessions;
        _hasher = hasher;
        _logger = logger;
    }

    public record LoginRequest(string Login, string Password);
    public record MeResponse(int Id, string Name, string Role, bool IsAdmin);

    // POST /api/auth/login — 200 + cookie; неверные данные — 401
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = _db.Users.FirstOrDefault(u => u.Login == request.Login);
        if (user is null)
        {
            // Одинаковый ответ и для неизвестного логина, и для неверного пароля
            return Unauthorized(Problem("Неверный логин или пароль"));
        }

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(Problem("Неверный логин или пароль"));
        }

        var token = _sessions.Create(user.Id);
        Response.Cookies.Append(HttpContextExtensions.CookieName, token, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            IsEssential = true
        });

        _logger.LogInformation("Login ok; userId={UserId}; role={Role}", user.Id, user.Role);
        return Ok(new MeResponse(user.Id, user.Name, user.Role, user.IsAdmin));
    }

    // POST /api/auth/logout — удаляет сессию и cookie
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        var token = Request.Cookies[HttpContextExtensions.CookieName];
        if (token is not null)
        {
            _sessions.Remove(token);
        }
        Response.Cookies.Delete(HttpContextExtensions.CookieName);
        return Ok(new { ok = true });
    }

    // GET /api/auth/me — кто вошёл (для восстановления экрана после F5)
    [HttpGet("me")]
    public IActionResult Me()
    {
        var user = HttpContext.GetUser();
        if (user is null)
        {
            return Unauthorized(Problem("Нет активной сессии"));
        }
        return Ok(new MeResponse(user.Id, user.Name, user.Role, user.IsAdmin));
    }


    public record RegisterStudentRequest(string Name, string Login, string Password);

    // Самостоятельная регистрация доступна только для роли Student.
    [HttpPost("register-student")]
    public async Task<IActionResult> RegisterStudent([FromBody] RegisterStudentRequest request)
    {
        var name = request.Name?.Trim() ?? "";
        var login = request.Login?.Trim().ToLowerInvariant() ?? "";
        if (name.Length < 2 || name.Length > 200)
            return BadRequest(new ProblemDetails { Title = "Некорректное имя", Detail = "Укажите ФИО от 2 до 200 символов." });
        if (login.Length < 3 || login.Length > 100 || login.Any(ch => !char.IsLetterOrDigit(ch) && ch != '_' && ch != '-'))
            return BadRequest(new ProblemDetails { Title = "Некорректный логин", Detail = "Логин: 3–100 символов, буквы, цифры, дефис или подчёркивание." });
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
            return BadRequest(new ProblemDetails { Title = "Слабый пароль", Detail = "Пароль должен содержать не менее 8 символов." });
        if (await _db.Users.AnyAsync(u => u.Login == login))
            return Conflict(new ProblemDetails { Title = "Логин занят", Detail = "Пользователь с таким логином уже существует." });

        var student = new AppUser { Name = name, Login = login, Role = "Student" };
        student.PasswordHash = _hasher.HashPassword(student, request.Password);
        _db.Users.Add(student);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Student account created; userId={UserId}", student.Id);
        return Ok(new MeResponse(student.Id, student.Name, student.Role, student.IsAdmin));
    }

    private ProblemDetails Problem(string detail) => new()
    {
        Status = StatusCodes.Status401Unauthorized,
        Title = "Требуется вход",
        Detail = detail
    };
}
