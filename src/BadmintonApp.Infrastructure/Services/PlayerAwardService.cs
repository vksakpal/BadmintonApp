using System.Globalization;
using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Aggregates.Awards;
using BadmintonApp.Domain.Aggregates.Matches;
using BadmintonApp.Domain.Repositories;

namespace BadmintonApp.Infrastructure.Services;

public sealed class PlayerAwardService(
    IBadmintonEventRepository eventRepository,
    IMatchRepository matchRepository,
    IPlayerAwardRepository awardRepository,
    IUnitOfWork unitOfWork) : IPlayerAwardService
{
    public async Task ComputeAndSavePlayerOfEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        var badmintonEvent = await eventRepository.GetByIdAsync(eventId, cancellationToken);
        if (badmintonEvent is null) return;

        var matches = await matchRepository.GetByEventIdAsync(eventId, cancellationToken);
        var completedMatches = matches.Where(m => m.Status == MatchStatus.Completed).ToList();

        if (completedMatches.Count == 0) return;

        var stats = ComputePlayerStats(completedMatches);
        var topPlayer = stats.OrderByDescending(s => s.Value.Wins).ThenByDescending(s => s.Value.Total).FirstOrDefault();
        if (topPlayer.Key == Guid.Empty) return;

        var award = PlayerAward.CreateForEvent(
            topPlayer.Key,
            badmintonEvent.GroupId,
            eventId,
            topPlayer.Value.Wins,
            topPlayer.Value.Total);

        await awardRepository.AddAsync(award, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ComputeAndSavePlayerOfWeekAsync(Guid groupId, int weekNumber, int year, CancellationToken cancellationToken = default)
    {
        var events = await eventRepository.GetCompletedByGroupIdInWeekAsync(groupId, weekNumber, year, cancellationToken);
        var allMatches = new List<Match>();

        foreach (var ev in events)
        {
            var matches = await matchRepository.GetByEventIdAsync(ev.Id, cancellationToken);
            allMatches.AddRange(matches.Where(m => m.Status == MatchStatus.Completed));
        }

        if (allMatches.Count == 0) return;

        var stats = ComputePlayerStats(allMatches);
        var topPlayer = stats.OrderByDescending(s => s.Value.Wins).ThenByDescending(s => s.Value.Total).FirstOrDefault();
        if (topPlayer.Key == Guid.Empty) return;

        var award = PlayerAward.CreateForWeek(
            topPlayer.Key,
            groupId,
            weekNumber,
            year,
            topPlayer.Value.Wins,
            topPlayer.Value.Total);

        await awardRepository.AddAsync(award, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static Dictionary<Guid, (int Wins, int Total)> ComputePlayerStats(IEnumerable<Match> matches)
    {
        var stats = new Dictionary<Guid, (int Wins, int Total)>();

        foreach (var match in matches)
        {
            var winnerIds = match.GetWinnerIds();
            foreach (var team in match.Teams)
            {
                if (!stats.ContainsKey(team.UserId))
                    stats[team.UserId] = (0, 0);

                var (wins, total) = stats[team.UserId];
                var won = winnerIds.Contains(team.UserId) ? 1 : 0;
                stats[team.UserId] = (wins + won, total + 1);
            }
        }

        return stats;
    }
}
