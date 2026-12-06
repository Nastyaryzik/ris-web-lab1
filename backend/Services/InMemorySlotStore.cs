namespace backend.Services;

using backend.Models;

/// <summary>
/// Учебное хранилище в памяти: после перезапуска сервера данные пропадают
/// (это ограничение ЛР7–8, записано в README). Потокобезопасность — через lock.
/// </summary>
public class InMemorySlotStore : ISlotStore
{
    private readonly List<Slot> _slots = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public IReadOnlyList<Slot> GetAll()
    {
        lock (_lock)
        {
            return _slots.ToList();
        }
    }

    public Slot? GetById(int id)
    {
        lock (_lock)
        {
            return _slots.FirstOrDefault(s => s.Id == id);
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

    // Список хранит те же объекты, что получил сервис, — изменения уже в нём.
    public Slot Update(Slot slot)
    {
        return slot;
    }
}
