using backend.Auth;
using backend.Data;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/disciplines")]
[Produces("application/json")]
public class DisciplinesController : ControllerBase
{
    private readonly AppDbContext _db;

    public DisciplinesController(AppDbContext db)
    {
        _db = db;
    }

    // Справочник нужен для выбора дисциплины по названию, а не ввода id вручную.
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        if (HttpContext.GetUser() is null)
        {
            throw new UnauthorizedException("Войдите в систему, чтобы просматривать дисциплины");
        }

        var disciplines = await _db.Disciplines
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(d => new { id = d.Id, name = d.Name })
            .ToListAsync(cancellationToken);

        return Ok(disciplines);
    }
}
