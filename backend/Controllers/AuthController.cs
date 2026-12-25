namespace backend.Controllers;

using backend.Auth;
using backend.Data;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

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
    public record MeResponse(int Id, string Name, string Role);

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = _db.Users.FirstOrDefault(u => u.Login == request.Login);
        if (user is null)
            return Unauthorized(Problem("Неверный логин или пароль"));

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            return Unauthorized(Problem("Неверный логин или пароль"));

        var token = _sessions.Create(user.Id);
        Response.Cookies.Append(HttpContextExtensions.CookieName, token, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            IsEssential = true
        });

        _logger.LogInformation("Login ok; userId={UserId}; role={Role}", user.Id, user.Role);
        return Ok(new MeResponse(user.Id, user.Name, user.Role));
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        var token = Request.Cookies[HttpContextExtensions.CookieName];
        if (token is not null) _sessions.Remove(token);
        Response.Cookies.Delete(HttpContextExtensions.CookieName);
        return Ok(new { ok = true });
    }

    [HttpGet("me")]
    public IActionResult Me()
    {
        var user = HttpContext.GetUser();
        if (user is null) return Unauthorized(Problem("Нет активной сессии"));
        return Ok(new MeResponse(user.Id, user.Name, user.Role));
    }

    private ProblemDetails Problem(string detail) => new()
    {
        Status = StatusCodes.Status401Unauthorized,
        Title = "Требуется вход",
        Detail = detail
    };
}
