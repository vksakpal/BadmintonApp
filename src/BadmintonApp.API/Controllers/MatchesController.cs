using BadmintonApp.Application.Features.Matches.Commands.CompleteMatch;
using BadmintonApp.Application.Features.Matches.Commands.CreateMatch;
using BadmintonApp.Application.Features.Matches.Commands.UpdateScore;
using BadmintonApp.Application.Features.Matches.Queries.GetEventMatches;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadmintonApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class MatchesController(IMediator mediator) : ControllerBase
{
    [HttpGet("event/{eventId:guid}")]
    public async Task<IActionResult> GetEventMatches(Guid eventId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEventMatchesQuery(eventId), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateMatch([FromBody] CreateMatchCommand command, CancellationToken cancellationToken)
    {
        var matchId = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetEventMatches), new { eventId = command.EventId }, new { id = matchId });
    }

    [HttpPut("{matchId:guid}/score")]
    public async Task<IActionResult> UpdateScore(Guid matchId, [FromBody] UpdateScoreRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(new UpdateScoreCommand(matchId, request.SetNumber, request.TeamAScore, request.TeamBScore), cancellationToken);
        return NoContent();
    }

    [HttpPut("{matchId:guid}/complete")]
    public async Task<IActionResult> CompleteMatch(Guid matchId, CancellationToken cancellationToken)
    {
        await mediator.Send(new CompleteMatchCommand(matchId), cancellationToken);
        return NoContent();
    }
}

public sealed record UpdateScoreRequest(int SetNumber, int TeamAScore, int TeamBScore);
