using BadmintonApp.Domain.Aggregates.Events.DomainEvents;
using BadmintonApp.Domain.Common;
using BadmintonApp.Domain.Exceptions;

namespace BadmintonApp.Domain.Aggregates.Events;

public sealed class BadmintonEvent : AggregateRoot
{
    public Guid GroupId { get; private set; }
    public string Title { get; private set; } = default!;
    public string? Location { get; private set; }
    public DateTime ScheduledAt { get; private set; }
    public Guid CreatedBy { get; private set; }
    public bool IsCompleted { get; private set; }

    private readonly List<Participant> _participants = [];
    public IReadOnlyList<Participant> Participants => _participants.AsReadOnly();

    private BadmintonEvent() { }

    public static BadmintonEvent Create(Guid groupId, string title, string? location, DateTime scheduledAt, Guid createdBy)
    {
        var badmintonEvent = new BadmintonEvent
        {
            GroupId = groupId,
            Title = title,
            Location = location,
            ScheduledAt = scheduledAt,
            CreatedBy = createdBy
        };
        var creator = Participant.Create(badmintonEvent.Id, createdBy);
        creator.Accept();
        badmintonEvent._participants.Add(creator);
        badmintonEvent.RaiseDomainEvent(new BadmintonEventCreatedEvent(BadmintonEventId: badmintonEvent.Id, GroupId: groupId, Title: title, CreatedBy: createdBy));
        return badmintonEvent;
    }

    public void InvitePlayer(Guid userId)
    {
        if (_participants.Any(p => p.UserId == userId))
            throw new DomainException("Player is already invited to this event.");

        var participant = Participant.Create(Id, userId);
        _participants.Add(participant);
        RaiseDomainEvent(new PlayerInvitedEvent(Id, userId));
    }

    public void AcceptInvitation(Guid userId)
    {
        var participant = GetParticipant(userId);
        participant.Accept();
        SetUpdatedAt();
    }

    public void DeclineInvitation(Guid userId)
    {
        var participant = GetParticipant(userId);
        participant.Decline();
        SetUpdatedAt();
    }

    public void Complete()
    {
        if (IsCompleted)
            throw new DomainException("Event is already completed.");
        IsCompleted = true;
        SetUpdatedAt();
    }

    public bool IsParticipant(Guid userId) =>
        _participants.Any(p => p.UserId == userId && p.Status == ParticipantStatus.Accepted);

    public IReadOnlyList<Guid> AcceptedParticipantIds =>
        _participants
            .Where(p => p.Status == ParticipantStatus.Accepted)
            .Select(p => p.UserId)
            .ToList()
            .AsReadOnly();

    private Participant GetParticipant(Guid userId) =>
        _participants.FirstOrDefault(p => p.UserId == userId)
        ?? throw new DomainException("User is not invited to this event.");
}
