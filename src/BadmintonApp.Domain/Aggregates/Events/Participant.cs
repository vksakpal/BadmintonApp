using BadmintonApp.Domain.Common;

namespace BadmintonApp.Domain.Aggregates.Events;

public sealed class Participant : BaseEntity
{
    public Guid EventId { get; private set; }
    public Guid UserId { get; private set; }
    public ParticipantStatus Status { get; private set; }

    private Participant() { }

    internal static Participant Create(Guid eventId, Guid userId) =>
        new() { EventId = eventId, UserId = userId, Status = ParticipantStatus.Invited };

    internal void Accept()
    {
        Status = ParticipantStatus.Accepted;
        SetUpdatedAt();
    }

    internal void Decline()
    {
        Status = ParticipantStatus.Declined;
        SetUpdatedAt();
    }
}
