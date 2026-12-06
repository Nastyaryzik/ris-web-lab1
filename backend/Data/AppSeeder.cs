namespace backend.Data;

using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Учебное наполнение БД пользователями (ЛР11): если пользователей нет,
/// создаются три учётки с паролями, захешированными PasswordHasher
/// из ASP.NET Identity (PBKDF2 + соль). Открытых паролей в БД нет.
/// Учебные логины/пароли перечислены в README — вне учебного контура не используются.
/// </summary>
public static class AppSeeder
{
    public static async Task EnsureSeedDataAsync(AppDbContext db, ILogger logger)
    {
        try
        {
            if (await db.Users.AnyAsync())
            {
                return;
            }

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

            db.Disciplines.AddRange(
                new Discipline { Name = "Веб-программирование" },
                new Discipline { Name = "Базы данных" },
                new Discipline { Name = "Операционные системы" },
                new Discipline { Name = "Информационная безопасность" }
            );

            await db.SaveChangesAsync();
            logger.LogInformation("Учебные пользователи и дисциплины созданы (пароли захешированы)");
        }
        catch (Exception ex)
        {
            // Приложение должно стартовать и отвечать /health даже без БД
            logger.LogWarning("Seed пропущен: нет соединения с PostgreSQL ({ErrorType})", ex.GetType().Name);
        }
    }
}
