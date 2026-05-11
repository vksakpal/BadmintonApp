using BadmintonApp.Domain.Common;

namespace BadmintonApp.Domain.Aggregates.Events.DomainEvents;

public sealed record BadmintonEventCreatedEvent(Guid BadmintonEventId, Guid GroupId, string Title, Guid CreatedBy) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
