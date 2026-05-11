using BadmintonApp.Domain.Common;

namespace BadmintonApp.Domain.Aggregates.Users.Events;

public sealed record UserRegisteredEvent(Guid UserId, string Username, string Email) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
