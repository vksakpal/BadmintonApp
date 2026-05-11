using BadmintonApp.Domain.Common;

namespace BadmintonApp.Domain.Aggregates.Events.DomainEvents;

public sealed record PlayerInvitedEvent(Guid BadmintonEventId, Guid UserId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
