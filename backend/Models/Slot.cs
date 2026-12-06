namespace backend.Models;

/// <summary>
/// Слот консультации — главная сущность темы №3 «Запись на консультацию».
/// Статусы курса: New, InProgress, Closed, Cancelled.
/// Для моей темы: New — слот свободен, InProgress — на слот записан студент,
/// Closed — консультация проведена, Cancelled — слот отменён.
/// </summary>
public class Slot
{
    public int Id { get; set; }

    // Человеческий номер, например CON-2026-001
    public string Number { get; set; } = string.Empty;

    // Дата и время консультации (поле dateTime из контракта ЛР2)
    public System.DateTime DateTime { get; set; }

    public string Status { get; set; } = "New";

    // Ссылка на дисциплину (справочник); название хранится в Discipline, не здесь
    public int DisciplineId { get; set; }

    // Преподаватель, создавший слот
    public int TeacherId { get; set; }

    // Студент, записавшийся на слот; у нового слота отсутствует (nullable)
    public int? StudentId { get; set; }

    // Когда слот создан; значение по умолчанию ставит PostgreSQL (now())
    public System.DateTime CreatedAt { get; set; }
}
