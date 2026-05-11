using BadmintonApp.Domain.Common;

namespace BadmintonApp.Domain.Aggregates.Groups.Events;

public sealed record GroupCreatedEvent(Guid GroupId, string Name, Guid CreatedBy) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
