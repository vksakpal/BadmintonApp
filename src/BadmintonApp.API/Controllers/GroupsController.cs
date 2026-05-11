using BadmintonApp.Application.Features.Groups.Commands.AddMember;
using BadmintonApp.Application.Features.Groups.Commands.CreateGroup;
using BadmintonApp.Application.Features.Groups.Commands.PromoteToAdmin;
using BadmintonApp.Application.Features.Groups.Queries.GetMyGroups;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadmintonApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class GroupsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMyGroups(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMyGroupsQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateGroup([FromBody] CreateGroupCommand command, CancellationToken cancellationToken)
    {
        var groupId = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetMyGroups), new { id = groupId }, new { id = groupId });
    }

    [HttpPost("{groupId:guid}/members")]
    public async Task<IActionResult> AddMember(Guid groupId, [FromBody] AddMemberRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(new AddMemberCommand(groupId, request.UserId), cancellationToken);
        return NoContent();
    }

    [HttpPut("{groupId:guid}/members/{userId:guid}/promote")]
    public async Task<IActionResult> PromoteToAdmin(Guid groupId, Guid userId, CancellationToken cancellationToken)
    {
        await mediator.Send(new PromoteToAdminCommand(groupId, userId), cancellationToken);
        return NoContent();
    }
}

public sealed record AddMemberRequest(Guid UserId);
