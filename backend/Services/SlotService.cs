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
        return all.Where(slot => slot.StudentId == actor.Id ||
            (slot.Status == "New" && slot.StudentId is null && slot.DateTime > DateTime.UtcNow)).ToList();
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

        var startsAt = NormalizeUtc(request.DateTime.Value);
        var endsAt = request.EndDateTime is null
            ? startsAt.AddMinutes(30)
            : NormalizeUtc(request.EndDateTime.Value);

        if (startsAt <= DateTime.UtcNow)
            throw new ValidationException("dateTime: дата и время начала должны быть в будущем");
        if (endsAt <= startsAt)
            throw new ValidationException("endDateTime: время окончания должно быть позже времени начала");
        var description = request.Description?.Trim() ?? string.Empty;
        if (description.Length < 10 || description.Length > 500)
            throw new ValidationException("description: от 10 до 500 символов");

        var slot = new Slot
        {
            Status = "New",
            DateTime = startsAt,
            EndDateTime = endsAt,
            Description = description,
            DisciplineId = request.DisciplineId,
            TeacherId = actor.Id,
            StudentId = null
        };
        _store.Add(slot);
        slot.Number = $"CON-{slot.DateTime.Year}-{slot.Id:D3}";
        return slot;
    }

    private static DateTime NormalizeUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };

    // PATCH /student назначает студента, но не меняет статус.
    public Slot BookStudent(int id, BookSlotRequest request, AppUser actor)
    {
        if (actor.Role != RoleStudent)
            throw new ForbiddenException("Записаться на слот может студент");
        if (request.StudentId != actor.Id)
            throw new ForbiddenException("Записать на слот можно только себя");

        // При попытке записаться на уже занятый слот возвращаем 409,
        // а не 403 из проверки видимости чужой записи.
        var slot = _store.GetById(id) ?? throw new NotFoundException($"Слот {id} не найден");
        if (slot.Status != "New" || slot.StudentId is not null)
            throw new ConflictException($"Слот {slot.Number} уже занят или недоступен");
        if (slot.DateTime <= DateTime.UtcNow)
            throw new ConflictException($"Время записи на слот {slot.Number} уже прошло");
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
            if (status == "InProgress")
                throw new ConflictException("Статус InProgress устанавливает записавшийся студент отдельным PATCH /status");
        }
        else if (actor.Role == RoleStudent)
        {
            if (slot.StudentId != actor.Id)
                throw new ForbiddenException("Менять статус можно только у собственной записи");
            if (status != "InProgress" && status != "New")
                throw new ForbiddenException("Студент может подтвердить запись или отменить её");
        }
        else throw new ForbiddenException("Роль не позволяет менять статус слота");

        var allowedTransitions = new Dictionary<string, string[]>
        {
            ["New"] = new[] { "InProgress", "Cancelled" },
            ["InProgress"] = new[] { "Closed", "Cancelled", "New" },
            ["Closed"] = Array.Empty<string>(),
            ["Cancelled"] = Array.Empty<string>()
        };
        if (!allowedTransitions[slot.Status].Contains(status))
            throw new ConflictException($"Переход {slot.Status} → {status} запрещён правилами процесса");

        if (slot.Status == "InProgress" && status == "New") slot.StudentId = null;
        slot.Status = status;
        return _store.Update(slot);
    }

    private void EnsureCanSee(Slot slot, AppUser actor)
    {
        if (actor.Role == RoleTeacher && slot.TeacherId != actor.Id)
            throw new ForbiddenException("Преподаватель видит только свои слоты");
        if (actor.Role == RoleStudent && slot.StudentId != actor.Id &&
            (slot.Status != "New" || slot.StudentId is not null))
            throw new ForbiddenException("Студент видит свободные слоты и собственные записи");
        if (actor.Role != RoleTeacher && actor.Role != RoleStudent)
            throw new ForbiddenException("Роль не позволяет просматривать слот");
    }
}
