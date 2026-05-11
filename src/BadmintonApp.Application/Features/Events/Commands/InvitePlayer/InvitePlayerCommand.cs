using MediatR;

namespace BadmintonApp.Application.Features.Events.Commands.InvitePlayer;

public sealed record InvitePlayerCommand(Guid EventId, Guid UserId) : IRequest;
