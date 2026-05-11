using BadmintonApp.Domain.Common;

namespace BadmintonApp.Domain.Aggregates.Matches;

public sealed class MatchTeam : BaseEntity
{
    public Guid MatchId { get; private set; }
    public Guid UserId { get; private set; }
    public char Team { get; private set; } // 'A' or 'B'

    private MatchTeam() { }

    internal static MatchTeam Create(Guid matchId, Guid userId, char team) =>
        new() { MatchId = matchId, UserId = userId, Team = team };
}
