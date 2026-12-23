namespace backend.Data;

using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Идемпотентное учебное наполнение: пользователи и дисциплины проверяются
/// независимо. Частично заполненная БД не должна остаться без справочника.
/// Пароли хешируются PasswordHasher из ASP.NET Identity.
/// </summary>
public static class AppSeeder
{
    public static async Task EnsureSeedDataAsync(AppDbContext db, ILogger logger)
    {
        try
        {
            if (!await db.Users.AnyAsync())
            {
                var hasher = new PasswordHasher<AppUser>();
                var users = new List<AppUser>
                {
                    new() { Name = "Смирнова Ольга Ивановна", Login = "smirnova", Role = "Teacher" },
                    new() { Name = "Кузнецов Дмитрий Сергеевич", Login = "kuznetsov", Role = "Teacher" },
                    new() { Name = "Калоша Анастасия Андреевна", Login = "kalosha", Role = "Student" }
                };

                foreach (var user in users)
                {
                    var password = user.Role == "Teacher" ? "teacher123" : "student123";
                    user.PasswordHash = hasher.HashPassword(user, password);
                    db.Users.Add(user);
                }
            }

            // Администратор добавляется отдельно: он появится и в уже заполненной БД.
            if (!await db.Users.AnyAsync(u => u.Login == "admin"))
            {
                var admin = new AppUser { Name = "Администратор системы", Login = "admin", Role = "Teacher", IsAdmin = true };
                admin.PasswordHash = new PasswordHasher<AppUser>().HashPassword(admin, "admin12345");
                db.Users.Add(admin);
            }

            if (!await db.Disciplines.AnyAsync())
            {
                db.Disciplines.AddRange(
                    new Discipline { Name = "Веб-программирование" },
                    new Discipline { Name = "Базы данных" },
                    new Discipline { Name = "Операционные системы" },
                    new Discipline { Name = "Информационная безопасность" }
                );
            }

            await db.SaveChangesAsync();
            logger.LogInformation("Проверено учебное наполнение пользователей и дисциплин");
        }
        catch (Exception ex)
        {
            // Приложение должно стартовать и отвечать /health даже без соединения с БД.
            logger.LogWarning("Seed пропущен: нет соединения с PostgreSQL ({ErrorType})", ex.GetType().Name);
        }
    }
}
