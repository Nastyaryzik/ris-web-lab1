namespace backend.Services;

using backend.Dtos;
using backend.Models;

/// <summary>
/// Правила процесса «Запись на консультацию» — живут в сервисе,
/// а не в контроллере: контроллер только принимает HTTP.
/// С ЛР11 сервис проверяет и права: роль актёра и владельца слота.
/// </summary>
public interface ISlotService
{
    IReadOnlyList<Slot> GetAll(AppUser actor);
    Slot GetById(int id, AppUser actor);
    Slot Create(CreateSlotRequest request, AppUser actor);
    Slot BookStudent(int id, BookSlotRequest request, AppUser actor);
    Slot ChangeStatus(int id, UpdateStatusRequest request, AppUser actor);
}
