using backend.Auth;
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

// Маршруты главного объекта «Слот консультации» (контракт ЛР2).
// С ЛР11 все маршруты требуют входа: без сессии — 401,
// при недостаточных правах — 403 (проверяет сервис по роли и владельцу).
// Назначение студента и смена статуса — два разных PATCH.
// DELETE на курсе не используется; отмена — это статус Cancelled.
[ApiController]
[Route("api/slots")]
[Produces("application/json")]
public class SlotsController : ControllerBase
{
    private readonly ISlotService _service;

    // Сервис внедрён через DI: правила процесса не создаются через new.
    public SlotsController(ISlotService service)
    {
        _service = service;
    }

    // GET /api/slots — 200 и массив (может быть []); гость — 401
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SlotResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IReadOnlyList<SlotResponse>> GetAll()
    {
        var actor = RequireUser();
        return Ok(_service.GetAll(actor).Select(ToResponse).ToList());
    }

    // GET /api/slots/{id} — 200; 404 если слота нет; 403 если не виден роли
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SlotResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<SlotResponse> GetById(int id)
    {
        var actor = RequireUser();
        return Ok(ToResponse(_service.GetById(id, actor)));
    }

    // POST /api/slots — 201; поля не прошли проверку — 400; студент/гость — 401/403
    [HttpPost]
    [ProducesResponseType(typeof(SlotResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<SlotResponse> Create([FromBody] CreateSlotRequest request)
    {
        var actor = RequireUser();
        var slot = _service.Create(request, actor);
        return CreatedAtAction(nameof(GetById), new { id = slot.Id }, ToResponse(slot));
    }

    // PATCH /api/slots/{id}/student — записать студента (только студент, только себя)
    [HttpPatch("{id:int}/student")]
    [ProducesResponseType(typeof(SlotResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<SlotResponse> BookStudent(int id, [FromBody] BookSlotRequest request)
    {
        var actor = RequireUser();
        return Ok(ToResponse(_service.BookStudent(id, request, actor)));
    }

    // PATCH /api/slots/{id}/status — сменить статус (права проверяет сервис)
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(SlotResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<SlotResponse> ChangeStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        var actor = RequireUser();
        return Ok(ToResponse(_service.ChangeStatus(id, request, actor)));
    }

    // Личность не установлена — 401; установлена — работаем дальше
    private AppUser RequireUser()
    {
        return HttpContext.GetUser()
            ?? throw new UnauthorizedException("Войдите в систему, чтобы работать со слотами");
    }

    private static SlotResponse ToResponse(Slot slot) => new()
    {
        Id = slot.Id,
        Number = slot.Number,
        DateTime = slot.DateTime,
        Status = slot.Status,
        DisciplineId = slot.DisciplineId,
        TeacherId = slot.TeacherId,
        StudentId = slot.StudentId
    };
}
