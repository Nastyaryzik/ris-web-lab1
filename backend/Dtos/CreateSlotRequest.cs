namespace backend.Dtos;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Тело POST /api/slots — только изменяемые человеком поля.
/// id, number и status сервер назначает сам; client их не присылает.
/// Начиная с ЛР11 преподавателя (teacherId) сервер берёт из вошедшего
/// пользователя: слот создаётся от имени того, кто вошёл (см. README).
/// </summary>
public class CreateSlotRequest
{
    [Required(ErrorMessage = "dateTime: обязателен")]
    public DateTime? DateTime { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "disciplineId: целое число больше нуля")]
    public int DisciplineId { get; set; }
}
