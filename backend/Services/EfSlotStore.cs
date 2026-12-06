namespace backend.Services;

using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Хранилище слотов на EF Core + PostgreSQL (замена InMemorySlotStore из ЛР7–8).
/// Интерфейс ISlotStore прежний, поэтому контроллер и сервис не меняются.
/// После перезапуска сервера данные остаются в базе (рестарт-тест ЛР10).
/// </summary>
public class EfSlotStore : ISlotStore
{
    private readonly AppDbContext _db;

    public EfSlotStore(AppDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<Slot> GetAll()
    {
        return _db.Slots.AsNoTracking().OrderBy(s => s.Id).ToList();
    }

    public Slot? GetById(int id)
    {
        return _db.Slots.FirstOrDefault(s => s.Id == id);
    }

    public Slot Add(Slot slot)
    {
        _db.Slots.Add(slot);
        _db.SaveChanges(); // PostgreSQL присваивает машинный id

        // Требование ТЗ №8: человеческий номер CON-2026-001 из присвоенного id.
        slot.Number = $"CON-{slot.DateTime.Year}-{slot.Id:D3}";
        _db.SaveChanges();

        return slot;
    }

    public Slot Update(Slot slot)
    {
        _db.Slots.Update(slot);
        _db.SaveChanges();
        return slot;
    }
}
