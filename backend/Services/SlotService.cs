namespace backend.Services;

using backend.Dtos;
using backend.Models;

/// <summary>
/// Реализация правил процесса (хранилище — EF Core с ЛР10).
/// Роли из ТЗ ЛР1: Преподаватель и Студент.
/// 401 отдаёт контроллер (личность не установлена),
/// 403 — здесь (личность известна, действие запрещено).
/// </summary>
public class SlotService : ISlotService
{
    public const string RoleTeacher = "Teacher";
    public const string RoleStudent = "Student";

    private readonly ISlotStore _store;

    public SlotService(ISlotStore store)
    {
        _store = store;
    }

    // Просмотр списка: преподаватель — только свои слоты;
    // студент — свободные слоты всех преподавателей + свои записи.
    public IReadOnlyList<Slot> GetAll(AppUser actor)
    {
        var all = _store.GetAll();
        if (actor.Role == RoleTeacher)
        {
            return all.Where(s => s.TeacherId == actor.Id).ToList();
        }
        return all.Where(s => s.Status == "New" || s.StudentId == actor.Id).ToList();
    }

    public Slot GetById(int id, AppUser actor)
    {
        var slot = _store.GetById(id);
        if (slot is null)
        {
            throw new NotFoundException($"Слот {id} не найден");
        }
        EnsureCanSee(slot, actor);
        return slot;
    }

    // Создаёт слот только преподаватель; он создаёт его от своего имени:
    // teacherId берётся из вошедшего пользователя, а не из тела запроса.
    public Slot Create(CreateSlotRequest request, AppUser actor)
    {
        if (actor.Role != RoleTeacher)
        {
            throw new ForbiddenException("Слоты создаёт преподаватель");
        }
        if (request.DisciplineId <= 0)
        {
            throw new ValidationException("disciplineId: целое число больше нуля");
        }
        if (request.DateTime is null)
        {
            throw new ValidationException("dateTime: обязателен");
        }
        if (request.DateTime.Value <= System.DateTime.Now)
        {
            throw new ValidationException("dateTime: дата и время консультации должны быть в будущем");
        }

        var slot = new Slot
        {
            Status = "New", // статус назначает сервер, клиент его не присылает
            DateTime = request.DateTime.Value,
            DisciplineId = request.DisciplineId,
            TeacherId = actor.Id,
            StudentId = null
        };

        _store.Add(slot); // хранилище присваивает машинный id

        // Требование ТЗ №8: человеческий номер присваивается автоматически (CON-2026-001)
        slot.Number = $"CON-{slot.DateTime.Year}-{slot.Id:D3}";

        return slot;
    }

    // Записаться может только студент и только на себя (studentId = свой id).
    public Slot BookStudent(int id, BookSlotRequest request, AppUser actor)
    {
        if (actor.Role != RoleStudent)
        {
            throw new ForbiddenException("Записаться на слот может студент");
        }
        if (request.StudentId != actor.Id)
        {
            throw new ForbiddenException("Записать на слот можно только себя");
        }

        var slot = GetById(id, actor);

        // Требование ТЗ №9: запрещено записываться на уже занятый слот.
        if (slot.Status != "New")
        {
            throw new ConflictException($"Слот {slot.Number} не свободен (статус {slot.Status}), запись невозможна");
        }

        slot.StudentId = actor.Id;
        slot.Status = "InProgress"; // New → InProgress: студент записан
        return _store.Update(slot);
    }

    // Смена статуса: преподаватель — на своих слотах (Closed/Cancelled),
    // студент — отмена своей записи (InProgress → New).
    public Slot ChangeStatus(int id, UpdateStatusRequest request, AppUser actor)
    {
        var status = request.Status?.Trim();
        var allowed = new[] { "New", "InProgress", "Closed", "Cancelled" };
        if (string.IsNullOrEmpty(status) || !allowed.Contains(status))
        {
            throw new ValidationException("status: одно из значений New, InProgress, Closed, Cancelled");
        }

        var slot = _store.GetById(id);
        if (slot is null)
        {
            throw new NotFoundException($"Слот {id} не найден");
        }

        if (actor.Role == RoleTeacher)
        {
            // Преподаватель меняет статус только своих слотов (ТЗ, таблица ролей)
            if (slot.TeacherId != actor.Id)
            {
                throw new ForbiddenException("Преподаватель меняет статус только своих слотов");
            }
        }
        else if (actor.Role == RoleStudent)
        {
            // Студент может только отменить свою запись
            if (slot.StudentId != actor.Id)
            {
                throw new ForbiddenException("Отменить можно только свою запись");
            }
            if (status != "New")
            {
                throw new ForbiddenException("Студент может только отменить свою запись (статус New)");
            }
        }
        else
        {
            throw new ForbiddenException("Роль не позволяет менять статус слота");
        }

        // Правило курса: нельзя перевести в InProgress напрямую без исполнителя —
        // запись студента выполняет только PATCH /{id}/student. Отказ 409, не 400.
        if (status == "InProgress")
        {
            throw new ConflictException("Статус InProgress задаётся только через PATCH /api/slots/{id}/student");
        }

        var allowedTransitions = new Dictionary<string, string[]>
        {
            // New → Cancelled: преподаватель отменяет свободный слот.
            ["New"] = new[] { "Cancelled" },
            // InProgress → Closed: консультация проведена;
            // InProgress → Cancelled: преподаватель отменяет слот;
            // InProgress → New: студент отменил свою запись (студент отвязывается).
            ["InProgress"] = new[] { "Closed", "Cancelled", "New" },
            // Конечные статусы: переходов нет.
            ["Closed"] = Array.Empty<string>(),
            ["Cancelled"] = Array.Empty<string>()
        };

        if (!allowedTransitions[slot.Status].Contains(status))
        {
            throw new ConflictException($"Переход {slot.Status} → {status} запрещён правилами процесса");
        }

        if (slot.Status == "InProgress" && status == "New")
        {
            // Отмена записи: студент отвязывается от слота (ТЗ, критерий 3)
            slot.StudentId = null;
        }

        slot.Status = status;
        return _store.Update(slot);
    }

    private void EnsureCanSee(Slot slot, AppUser actor)
    {
        if (actor.Role == RoleTeacher)
        {
            if (slot.TeacherId != actor.Id)
            {
                throw new ForbiddenException("Преподаватель видит только свои слоты");
            }
        }
        else if (actor.Role == RoleStudent)
        {
            if (slot.Status != "New" && slot.StudentId != actor.Id)
            {
                throw new ForbiddenException("Студент видит свободные слоты и свои записи");
            }
        }
        else
        {
            throw new ForbiddenException("Роль не позволяет просматривать слот");
        }
    }
}
