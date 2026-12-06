using backend.Auth;
using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using backend.Middleware;
using backend.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ЛР10: хранилище слотов переехало из памяти в PostgreSQL через EF Core.
// Интерфейс ISlotStore тот же — контроллер и правила процесса не изменились.
// Строка подключения читается по ключу ConnectionStrings:Default;
// пароль задаётся локально через dotnet user-secrets (в Git его нет).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<ISlotStore, EfSlotStore>();

// Правила процесса «Запись на консультацию» — отдельный сервис.
builder.Services.AddScoped<ISlotService, SlotService>();

// ЛР11: сессии входа и хеширование паролей (PasswordHasher из ASP.NET Identity).
builder.Services.AddSingleton<SessionStore>();
builder.Services.AddScoped<PasswordHasher<AppUser>>();

// ЛР12: CORS — конкретный origin фронтенда, не «*».
// AllowCredentials обязателен: fetch со стороны Vue шлёт cookie сессии.
const string CorsFrontend = "_frontend";
builder.Services.AddCors(options => options.AddPolicy(CorsFrontend, policy =>
    policy.WithOrigins("http://localhost:5173")
          .AllowCredentials()
          .AllowAnyHeader()
          .AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ЛР12: CORS до контроллеров.
app.UseCors(CorsFrontend);

// Единая обработка ошибок: 400/404/409/401/403 понятным сообщением,
// неожиданный сбой — безопасный 500 без stack trace (строка — в лог сервера).
app.UseMiddleware<ExceptionHandlingMiddleware>();

// ЛР11: определяем пользователя по cookie до контроллеров.
app.UseMiddleware<CurrentUserMiddleware>();

app.MapControllers();

// ЛР11: учебные пользователи и дисциплины (пароли хешируются при создании).
using (var scope = app.Services.CreateScope())
{
    var seederLogger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    await AppSeeder.EnsureSeedDataAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), seederLogger);
}

// Служебные адреса ЛР7.
// /health — только «процесс запущен и отвечает» (liveness):
// он НЕ принимает поля слота (dateTime, disciplineId, teacherId)
// и НЕ доказывает, что работает создание записей — оно появится в ЛР8.
app.MapGet("/health", () => Results.Ok("ok"));

app.MapGet("/info", () => Results.Json(new
{
    app = "Система записи студентов на консультации",
    environment = app.Environment.EnvironmentName,
    lab = "ЛР7: каркас Web API"
}));

app.Run();
