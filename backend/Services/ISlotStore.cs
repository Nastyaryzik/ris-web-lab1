namespace backend.Services;

using backend.Models;

/// <summary>
/// Хранилище слотов консультаций.
/// ЛР7–8: список в памяти. ЛР10: реализация на EF Core + PostgreSQL
/// с тем же интерфейсом — контроллер и сервис не меняются.
/// </summary>
public interface ISlotStore
{
    IReadOnlyList<Slot> GetAll();
    Slot? GetById(int id);
    Slot Add(Slot slot);
    Slot Update(Slot slot);
}
