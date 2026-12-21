namespace backend.Services;

using backend.Models;

public interface ISlotStore
{
    IReadOnlyList<Slot> GetAll();
    Slot? GetById(int id);
    Slot Add(Slot slot);
    Slot Update(Slot slot);
    bool DisciplineExists(int disciplineId);

    // Атомарная запись: только один запрос может перевести New → InProgress.
    bool TryBook(int id, int studentId);
}
