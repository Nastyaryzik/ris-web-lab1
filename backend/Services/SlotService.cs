namespace backend.Services;

using backend.Dtos;
using backend.Models;

public class SlotService : ISlotService
{
    public const string RoleTeacher = "Teacher";
    public const string RoleStudent = "Student";
    private readonly ISlotStore _store;

    public SlotService(ISlotStore store) => _store = store;

    public IReadOnlyList<Slot> GetAll(AppUser actor)
    {
        var all = _store.GetAll();
        if (actor.Role == RoleTeacher)
            return all.Where(slot => slot.TeacherId == actor.Id).ToList();

        return all.Where(slot => slot.Status == "New" || slot.StudentId == actor.Id).ToList();
    }

    public Slot GetById(int id, AppUser actor)
    {
        var slot = _store.GetById(id) ?? throw new NotFoundException($"Слот {id} не найден");
        EnsureCanSee(slot, actor);
        return slot;
    }

    public Slot Create(CreateSlotRequest request, AppUser actor)
    {
        if (actor.Role != RoleTeacher)
            throw new ForbiddenException("Слоты создаёт преподаватель");
        if (request.DisciplineId <= 0 || !_store.DisciplineExists(request.DisciplineId))
            throw new ValidationException("disciplineId: выберите существующую дисциплину из справочника");
        if (request.DateTime is null)
            throw new ValidationException("dateTime: обязателен");
        var startsAt = request.DateTime.Value.Kind switch
        {
            DateTimeKind.Utc => request.DateTime.Value,
            DateTimeKind.Local => request.DateTime.Value.ToUniversalTime(),
            // datetime-local не содержит часовой пояс; клиент отправляет ISO UTC (суффикс Z).
            // Для старых клиентов без offset трактуем значение как UTC, чтобы Npgsql не получил Unspecified.
            _ => DateTime.SpecifyKind(request.DateTime.Value, DateTimeKind.Utc)
        };
        if (startsAt <= DateTime.UtcNow)
            throw new ValidationException("dateTime: дата и время консультации должны быть в будущем");

        var slot = new Slot
        {
            Status = "New",
            DateTime = startsAt,
            DisciplineId = request.DisciplineId,
            TeacherId = actor.Id,
            StudentId = null
        };
        _store.Add(slot);
        slot.Number = $"CON-{slot.DateTime.Year}-{slot.Id:D3}";
        return slot;
    }

    public Slot BookStudent(int id, BookSlotRequest request, AppUser actor)
    {
        if (actor.Role != RoleStudent)
            throw new ForbiddenException("Записаться на слот может студент");
        if (request.StudentId != actor.Id)
            throw new ForbiddenException("Записать на слот можно только себя");

        var slot = GetById(id, actor);
        if (slot.Status != "New")
            throw new ConflictException($"Слот {slot.Number} не свободен (статус {slot.Status}), запись невозможна");

        if (!_store.TryBook(id, actor.Id))
            throw new ConflictException("Слот уже занят другим студентом. Обновите список и выберите другое время.");

        return _store.GetById(id) ?? throw new NotFoundException($"Слот {id} не найден");
    }

    public Slot ChangeStatus(int id, UpdateStatusRequest request, AppUser actor)
    {
        var status = request.Status?.Trim();
        var allowed = new[] { "New", "InProgress", "Closed", "Cancelled" };
        if (string.IsNullOrEmpty(status) || !allowed.Contains(status))
            throw new ValidationException("status: одно из значений New, InProgress, Closed, Cancelled");

        var slot = _store.GetById(id) ?? throw new NotFoundException($"Слот {id} не найден");

        if (actor.Role == RoleTeacher)
        {
            if (slot.TeacherId != actor.Id)
                throw new ForbiddenException("Преподаватель меняет статус только своих слотов");
        }
        else if (actor.Role == RoleStudent)
        {
            if (slot.StudentId != actor.Id)
                throw new ForbiddenException("Отменить можно только свою запись");
            if (status != "New")
                throw new ForbiddenException("Студент может только отменить свою запись (статус New)");
        }
        else
        {
            throw new ForbiddenException("Роль не позволяет менять статус слота");
        }

        if (status == "InProgress")
            throw new ConflictException("Статус InProgress задаётся только через PATCH /api/slots/{id}/student");

        var allowedTransitions = new Dictionary<string, string[]>
        {
            ["New"] = new[] { "Cancelled" },
            ["InProgress"] = new[] { "Closed", "Cancelled", "New" },
            ["Closed"] = Array.Empty<string>(),
            ["Cancelled"] = Array.Empty<string>()
        };

        if (!allowedTransitions[slot.Status].Contains(status))
            throw new ConflictException($"Переход {slot.Status} → {status} запрещён правилами процесса");

        if (slot.Status == "InProgress" && status == "New")
            slot.StudentId = null;

        slot.Status = status;
        return _store.Update(slot);
    }

    private void EnsureCanSee(Slot slot, AppUser actor)
    {
        if (actor.Role == RoleTeacher && slot.TeacherId != actor.Id)
            throw new ForbiddenException("Преподаватель видит только свои слоты");

        if (actor.Role == RoleStudent && slot.Status != "New" && slot.StudentId != actor.Id)
            throw new ForbiddenException("Студент видит свободные слоты и свои записи");

        if (actor.Role != RoleTeacher && actor.Role != RoleStudent)
            throw new ForbiddenException("Роль не позволяет просматривать слот");
    }
}
