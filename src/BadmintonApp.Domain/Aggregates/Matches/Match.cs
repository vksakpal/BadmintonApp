using BadmintonApp.Domain.Aggregates.Matches.Events;
using BadmintonApp.Domain.Common;
using BadmintonApp.Domain.Exceptions;

namespace BadmintonApp.Domain.Aggregates.Matches;

public sealed class Match : AggregateRoot
{
    public Guid BadmintonEventId { get; private set; }
    public Guid CreatedBy { get; private set; }
    public MatchStatus Status { get; private set; } = MatchStatus.Ongoing;

    private readonly List<MatchTeam> _teams = [];
    private readonly List<MatchSet> _sets = [];

    public IReadOnlyList<MatchTeam> Teams => _teams.AsReadOnly();
    public IReadOnlyList<MatchSet> Sets => _sets.AsReadOnly();

    private Match() { }

    public static Match Create(Guid badmintonEventId, Guid createdBy, IEnumerable<Guid> teamAPlayerIds, IEnumerable<Guid> teamBPlayerIds)
    {
        var match = new Match
        {
            BadmintonEventId = badmintonEventId,
            CreatedBy = createdBy
        };

        foreach (var playerId in teamAPlayerIds)
            match._teams.Add(MatchTeam.Create(match.Id, playerId, 'A'));

        foreach (var playerId in teamBPlayerIds)
            match._teams.Add(MatchTeam.Create(match.Id, playerId, 'B'));

        match._sets.Add(MatchSet.Create(match.Id, 1));
        return match;
    }

    public void UpdateSetScore(int setNumber, int teamAScore, int teamBScore)
    {
        EnsureOngoing();
        var set = _sets.FirstOrDefault(s => s.SetNumber == setNumber)
            ?? throw new DomainException($"Set {setNumber} does not exist.");
        set.UpdateScore(teamAScore, teamBScore);
        SetUpdatedAt();
    }

    public void AddSet()
    {
        EnsureOngoing();
        var nextSetNumber = _sets.Count + 1;
        if (nextSetNumber > 3)
            throw new DomainException("A match cannot have more than 3 sets.");
        _sets.Add(MatchSet.Create(Id, nextSetNumber));
        SetUpdatedAt();
    }

    public void Complete()
    {
        EnsureOngoing();
        Status = MatchStatus.Completed;
        SetUpdatedAt();

        var winnerIds = GetWinnerIds();
        RaiseDomainEvent(new MatchCompletedEvent(Id, BadmintonEventId, winnerIds));
    }

    public IReadOnlyList<Guid> GetWinnerIds()
    {
        var teamAWins = _sets.Count(s => s.Score.HasWinner() && s.Score.TeamA > s.Score.TeamB);
        var teamBWins = _sets.Count(s => s.Score.HasWinner() && s.Score.TeamB > s.Score.TeamA);

        if (teamAWins > teamBWins)
            return _teams.Where(t => t.Team == 'A').Select(t => t.UserId).ToList().AsReadOnly();
        if (teamBWins > teamAWins)
            return _teams.Where(t => t.Team == 'B').Select(t => t.UserId).ToList().AsReadOnly();

        return [];
    }

    private void EnsureOngoing()
    {
        if (Status == MatchStatus.Completed)
            throw new DomainException("Match is already completed.");
    }
}
