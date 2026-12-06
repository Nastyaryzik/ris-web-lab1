namespace backend.Dtos;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Тело PATCH /api/slots/{id}/status — отдельно от назначения студента.
/// Допустимые статусы курса: New, InProgress, Closed, Cancelled.
/// </summary>
public class UpdateStatusRequest
{
    [Required(ErrorMessage = "status: обязателен")]
    public string? Status { get; set; }
}
