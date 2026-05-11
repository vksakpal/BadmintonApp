using BadmintonApp.Domain.Common;

namespace BadmintonApp.Domain.Aggregates.Awards;

public sealed class PlayerAward : AggregateRoot
{
    public Guid UserId { get; private set; }
    public Guid GroupId { get; private set; }
    public AwardType Type { get; private set; }

    // For PlayerOfEvent: the BadmintonEvent Id; for PlayerOfWeek: null
    public Guid? ReferenceEventId { get; private set; }

    // ISO week number and year for PlayerOfWeek
    public int? WeekNumber { get; private set; }
    public int? Year { get; private set; }

    public int Wins { get; private set; }
    public int TotalMatches { get; private set; }

    private PlayerAward() { }

    public static PlayerAward CreateForEvent(Guid userId, Guid groupId, Guid eventId, int wins, int totalMatches) =>
        new()
        {
            UserId = userId,
            GroupId = groupId,
            Type = AwardType.PlayerOfEvent,
            ReferenceEventId = eventId,
            Wins = wins,
            TotalMatches = totalMatches
        };

    public static PlayerAward CreateForWeek(Guid userId, Guid groupId, int weekNumber, int year, int wins, int totalMatches) =>
        new()
        {
            UserId = userId,
            GroupId = groupId,
            Type = AwardType.PlayerOfWeek,
            WeekNumber = weekNumber,
            Year = year,
            Wins = wins,
            TotalMatches = totalMatches
        };
}
