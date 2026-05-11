using BadmintonApp.Domain.Common;

namespace BadmintonApp.Domain.Aggregates.Matches;

public sealed class MatchSet : BaseEntity
{
    public Guid MatchId { get; private set; }
    public int SetNumber { get; private set; }
    public Score Score { get; private set; } = Score.Zero;

    private MatchSet() { }

    internal static MatchSet Create(Guid matchId, int setNumber) =>
        new() { MatchId = matchId, SetNumber = setNumber };

    internal void UpdateScore(int teamAScore, int teamBScore)
    {
        Score = new Score(teamAScore, teamBScore);
        SetUpdatedAt();
    }
}
