namespace backend.Services;

/// <summary>
/// Ошибки правил процесса. Контроллер и middleware превращают их
/// в HTTP-коды: ValidationException → 400, NotFoundException → 404,
/// ConflictException → 409 (не 400: поле корректно, конфликт — в состоянии),
/// UnauthorizedException → 401 (личность не установлена),
/// ForbiddenException → 403 (личность известна, действие запрещено).
/// </summary>
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}

public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message) { }
}

public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message) { }
}
