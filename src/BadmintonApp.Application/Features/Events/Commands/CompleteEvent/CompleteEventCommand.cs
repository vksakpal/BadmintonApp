using MediatR;

namespace BadmintonApp.Application.Features.Events.Commands.CompleteEvent;

public sealed record CompleteEventCommand(Guid EventId) : IRequest;
