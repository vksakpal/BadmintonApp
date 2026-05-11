using BadmintonApp.Domain.Aggregates.Events;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Events.Queries.GetGroupEvents;

public sealed class GetGroupEventsQueryHandler(
    IBadmintonEventRepository eventRepository) : IRequestHandler<GetGroupEventsQuery, IReadOnlyList<EventDto>>
{
    public async Task<IReadOnlyList<EventDto>> Handle(GetGroupEventsQuery request, CancellationToken cancellationToken)
    {
        var events = await eventRepository.GetByGroupIdAsync(request.GroupId, cancellationToken);
        return events.Select(e => new EventDto(
            e.Id,
            e.GroupId,
            e.Title,
            e.Location,
            e.ScheduledAt,
            e.CreatedBy,
            e.IsCompleted,
            e.AcceptedParticipantIds.Count)).ToList();
    }
}
