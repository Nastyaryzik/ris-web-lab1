namespace backend.Services;

using backend.Models;

public class InMemorySlotStore : ISlotStore
{
    private readonly List<Slot> _slots = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public IReadOnlyList<Slot> GetAll()
    {
        lock (_lock) return _slots.Select(Clone).ToList();
    }

    public Slot? GetById(int id)
    {
        lock (_lock)
        {
            var slot = _slots.FirstOrDefault(item => item.Id == id);
            return slot is null ? null : Clone(slot);
        }
    }

    public Slot Add(Slot slot)
    {
        lock (_lock)
        {
            slot.Id = _nextId++;
            _slots.Add(slot);
            return slot;
        }
    }

    public Slot Update(Slot slot)
    {
        lock (_lock)
        {
            var index = _slots.FindIndex(item => item.Id == slot.Id);
            if (index < 0) throw new InvalidOperationException("Слот больше не существует");
            _slots[index] = Clone(slot);
            return slot;
        }
    }

    public bool DisciplineExists(int disciplineId) => disciplineId >= 1 && disciplineId <= 4;

    public bool TryBook(int id, int studentId)
    {
        lock (_lock)
        {
            var slot = _slots.FirstOrDefault(item => item.Id == id);
            if (slot is null || slot.Status != "New" || slot.StudentId is not null) return false;
            slot.StudentId = studentId;
            // Статус остаётся New до отдельного PATCH /status.
            return true;
        }
    }

    private static Slot Clone(Slot slot) => new()
    {
        Id = slot.Id,
        Number = slot.Number,
        DateTime = slot.DateTime,
        EndDateTime = slot.EndDateTime,
        Description = slot.Description,
        Status = slot.Status,
        DisciplineId = slot.DisciplineId,
        TeacherId = slot.TeacherId,
        StudentId = slot.StudentId,
        CreatedAt = slot.CreatedAt
    };
}
