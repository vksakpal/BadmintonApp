using BadmintonApp.Domain.Common;

namespace BadmintonApp.Domain.Aggregates.Matches.Events;

public sealed record MatchCompletedEvent(Guid MatchId, Guid BadmintonEventId, IReadOnlyList<Guid> WinnerIds) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
