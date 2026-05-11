using BadmintonApp.Domain.Aggregates.Events;
using MediatR;

namespace BadmintonApp.Application.Features.Events.Queries.GetGroupEvents;

public sealed record GetGroupEventsQuery(Guid GroupId) : IRequest<IReadOnlyList<EventDto>>;

public sealed record EventDto(
    Guid Id,
    Guid GroupId,
    string Title,
    string? Location,
    DateTime ScheduledAt,
    Guid CreatedBy,
    bool IsCompleted,
    int AcceptedParticipantsCount);
