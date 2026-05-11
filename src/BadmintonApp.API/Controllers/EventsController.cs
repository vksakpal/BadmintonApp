using BadmintonApp.Application.Features.Events.Commands.CompleteEvent;
using BadmintonApp.Application.Features.Events.Commands.CreateEvent;
using BadmintonApp.Application.Features.Events.Commands.InvitePlayer;
using BadmintonApp.Application.Features.Events.Commands.RespondToInvitation;
using BadmintonApp.Application.Features.Events.Queries.GetGroupEvents;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadmintonApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class EventsController(IMediator mediator) : ControllerBase
{
    [HttpGet("group/{groupId:guid}")]
    public async Task<IActionResult> GetGroupEvents(Guid groupId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGroupEventsQuery(groupId), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateEvent([FromBody] CreateEventCommand command, CancellationToken cancellationToken)
    {
        var eventId = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetGroupEvents), new { groupId = command.GroupId }, new { id = eventId });
    }

    [HttpPost("{eventId:guid}/invite")]
    public async Task<IActionResult> InvitePlayer(Guid eventId, [FromBody] InvitePlayerRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(new InvitePlayerCommand(eventId, request.UserId), cancellationToken);
        return NoContent();
    }

    [HttpPut("{eventId:guid}/respond")]
    public async Task<IActionResult> RespondToInvitation(Guid eventId, [FromBody] RespondRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(new RespondToInvitationCommand(eventId, request.Accept), cancellationToken);
        return NoContent();
    }

    [HttpPut("{eventId:guid}/complete")]
    public async Task<IActionResult> CompleteEvent(Guid eventId, CancellationToken cancellationToken)
    {
        await mediator.Send(new CompleteEventCommand(eventId), cancellationToken);
        return NoContent();
    }
}

public sealed record InvitePlayerRequest(Guid UserId);
public sealed record RespondRequest(bool Accept);
