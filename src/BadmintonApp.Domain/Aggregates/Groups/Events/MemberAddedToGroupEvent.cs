using BadmintonApp.Domain.Common;

namespace BadmintonApp.Domain.Aggregates.Groups.Events;

public sealed record MemberAddedToGroupEvent(Guid GroupId, Guid UserId, GroupRole Role) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
