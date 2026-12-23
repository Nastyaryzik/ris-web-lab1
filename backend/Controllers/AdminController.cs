namespace backend.Controllers;

using backend.Auth;
using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/admin")]
[Produces("application/json")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher<AppUser> _hasher;

    public AdminController(AppDbContext db, PasswordHasher<AppUser> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public record CreateTeacherRequest(string Name, string Login, string Password);

    [HttpPost("teachers")]
    public async Task<IActionResult> CreateTeacher([FromBody] CreateTeacherRequest request)
    {
        var admin = HttpContext.GetUser();
        if (admin is null) return Unauthorized(new ProblemDetails { Title = "Требуется вход" });
        if (!admin.IsAdmin) return StatusCode(403, new ProblemDetails { Title = "Недостаточно прав", Detail = "Создавать преподавателей может только администратор." });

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

        var teacher = new AppUser { Name = name, Login = login, Role = "Teacher" };
        teacher.PasswordHash = _hasher.HashPassword(teacher, request.Password);
        _db.Users.Add(teacher);
        await _db.SaveChangesAsync();
        return Created($"/api/admin/teachers/{teacher.Id}", new { teacher.Id, teacher.Name, teacher.Login, teacher.Role });
    }
}
