namespace backend.Dtos;

/// <summary>
/// Ответ сервера по слоту: id, number (CON-2026-001), dateTime, status,
/// ссылки на дисциплину, преподавателя и студента (nullable).
/// </summary>
public class SlotResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateTime DateTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public int DisciplineId { get; set; }
    public int TeacherId { get; set; }
    public int? StudentId { get; set; }
}
