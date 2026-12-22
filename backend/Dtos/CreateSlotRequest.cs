namespace backend.Dtos;

using System.ComponentModel.DataAnnotations;

/// <summary>Тело POST /api/slots. Преподаватель определяется по сессии.</summary>
public class CreateSlotRequest
{
    [Required(ErrorMessage = "dateTime: обязателен")]
    public DateTime? DateTime { get; set; }

    // Необязательное для совместимости старых клиентов: если не передано,
    // сервер назначает стандартную длительность 30 минут.
    public DateTime? EndDateTime { get; set; }

    [StringLength(2000, ErrorMessage = "description: не более 2000 символов")]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "disciplineId: целое число больше нуля")]
    public int DisciplineId { get; set; }
}
