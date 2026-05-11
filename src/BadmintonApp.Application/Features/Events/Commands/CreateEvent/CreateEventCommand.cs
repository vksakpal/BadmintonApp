using MediatR;

namespace BadmintonApp.Application.Features.Events.Commands.CreateEvent;

public sealed record CreateEventCommand(Guid GroupId, string Title, string? Location, DateTime ScheduledAt) : IRequest<Guid>;
