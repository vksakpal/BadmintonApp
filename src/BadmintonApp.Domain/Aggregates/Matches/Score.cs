using BadmintonApp.Domain.Exceptions;

namespace BadmintonApp.Domain.Aggregates.Matches;

public sealed record Score
{
    public int TeamA { get; }
    public int TeamB { get; }

    public Score(int teamA, int teamB)
    {
        if (teamA < 0 || teamB < 0)
            throw new DomainException("Score cannot be negative.");
        TeamA = teamA;
        TeamB = teamB;
    }

    public static Score Zero => new(0, 0);

    public bool HasWinner(int pointsToWin = 21, int minLeadToWin = 2) =>
        (TeamA >= pointsToWin || TeamB >= pointsToWin) &&
        Math.Abs(TeamA - TeamB) >= minLeadToWin;

    public Guid? WinnerId(Guid teamAId, Guid teamBId) =>
        HasWinner()
            ? TeamA > TeamB ? teamAId : teamBId
            : null;
}
