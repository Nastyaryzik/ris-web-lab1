namespace backend.Middleware;

using backend.Services;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Единая обработка ошибок: доменные исключения → 400/404/409 с понятным
/// сообщением; неожиданное исключение → безопасный 500 ProblemDetails без
/// stack trace, путей и тела запроса; в журнал сервера — одна понятная строка.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var (status, title) = ex switch
            {
                ValidationException => (StatusCodes.Status400BadRequest, "Некорректный запрос"),
                NotFoundException => (StatusCodes.Status404NotFound, "Не найдено"),
                ConflictException => (StatusCodes.Status409Conflict, "Конфликт состояния процесса"),
                UnauthorizedException => (StatusCodes.Status401Unauthorized, "Требуется вход"),
                ForbiddenException => (StatusCodes.Status403Forbidden, "Недостаточно прав"),
                _ => (StatusCodes.Status500InternalServerError, "Внутренняя ошибка сервера")
            };

            if (status == StatusCodes.Status500InternalServerError)
            {
                // Клиенту — только безопасное сообщение; stack trace остаётся в логе сервера.
                _logger.LogError(
                    "Request failed; path={Path}; error={ErrorType}; message={Message}",
                    context.Request.Path, ex.GetType().Name, ex.Message);
            }

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status == StatusCodes.Status500InternalServerError
                    ? "Неожиданная ошибка; подробности в журнале сервера."
                    : ex.Message,
                Instance = context.Request.Path
            };

            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
