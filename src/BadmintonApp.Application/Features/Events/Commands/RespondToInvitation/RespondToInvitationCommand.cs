using MediatR;

namespace BadmintonApp.Application.Features.Events.Commands.RespondToInvitation;

public sealed record RespondToInvitationCommand(Guid EventId, bool Accept) : IRequest;
