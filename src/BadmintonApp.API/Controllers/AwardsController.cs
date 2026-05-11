using BadmintonApp.Application.Features.Awards.Queries.GetPlayerOfWeek;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadmintonApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class AwardsController(IMediator mediator) : ControllerBase
{
    [HttpGet("group/{groupId:guid}/player-of-week")]
    public async Task<IActionResult> GetPlayerOfWeek(Guid groupId, [FromQuery] int weekNumber, [FromQuery] int year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPlayerOfWeekQuery(groupId, weekNumber, year), cancellationToken);
        if (result is null) return NotFound();
        return Ok(result);
    }
}
