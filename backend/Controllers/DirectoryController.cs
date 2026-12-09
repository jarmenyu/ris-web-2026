using LiftService.Api.Auth;
using LiftService.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LiftService.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public sealed class DirectoryController(AppDbContext db) : ControllerBase
{
    [HttpGet("lifts")]
    public async Task<IActionResult> Lifts(CancellationToken cancellationToken)
    {
        var actor = SessionUser.From(User);
        var query = db.Lifts.AsNoTracking();
        if (actor.Role == Roles.Watchman)
            query = query.Where(lift => lift.BuildingId == actor.BuildingId);

        return Ok(await query.OrderBy(lift => lift.Id)
            .Select(lift => new { lift.Id, lift.Name, lift.BuildingId, BuildingName = lift.Building.Name })
            .ToListAsync(cancellationToken));
    }

    [Authorize(Roles = Roles.Master)]
    [HttpGet("users")]
    public async Task<IActionResult> Mechanics([FromQuery] string? role, CancellationToken cancellationToken)
    {
        if (role != Roles.Mechanic)
            return Problem(statusCode: 400, title: "Укажите role=Mechanic.");

        return Ok(await db.Users.AsNoTracking().Where(user => user.Role == Roles.Mechanic)
            .OrderBy(user => user.FullName).Select(user => new { user.Id, user.FullName })
            .ToListAsync(cancellationToken));
    }
}
