namespace backend.Services;

using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

public class EfSlotStore : ISlotStore
{
    private readonly AppDbContext _db;

    public EfSlotStore(AppDbContext db) => _db = db;

    public IReadOnlyList<Slot> GetAll() =>
        _db.Slots.AsNoTracking().OrderBy(s => s.Id).ToList();

    public Slot? GetById(int id) => _db.Slots.FirstOrDefault(s => s.Id == id);

    public Slot Add(Slot slot)
    {
        // number уникален и обязателен, поэтому нельзя сначала вставлять пустую строку,
        // а затем менять её: второй INSERT с пустым number нарушил бы UNIQUE.
        using var transaction = _db.Database.BeginTransaction();
        slot.Number = $"TMP-{Guid.NewGuid():N}"[..32];
        _db.Slots.Add(slot);
        _db.SaveChanges();

        slot.Number = $"CON-{slot.DateTime.Year}-{slot.Id:D3}";
        _db.SaveChanges();
        transaction.Commit();
        return slot;
    }

    public Slot Update(Slot slot)
    {
        _db.Slots.Update(slot);
        _db.SaveChanges();
        return slot;
    }

    public bool DisciplineExists(int disciplineId) =>
        _db.Disciplines.Any(discipline => discipline.Id == disciplineId);

    public bool TryBook(int id, int studentId)
    {
        // Один условный UPDATE исключает двойную запись на один свободный слот.
        var changed = _db.Slots
            .Where(slot => slot.Id == id && slot.Status == "New" && slot.StudentId == null)
            .ExecuteUpdate(update => update
                .SetProperty(slot => slot.StudentId, studentId)
                .SetProperty(slot => slot.Status, "InProgress"));

        if (changed == 1)
        {
            // ExecuteUpdate не синхронизирует EF ChangeTracker. GetById в этом
            // же HTTP-запросе иначе вернул бы старые Status и StudentId.
            _db.ChangeTracker.Clear();
            return true;
        }

        return false;
    }
}
