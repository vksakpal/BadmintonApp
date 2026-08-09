using BadmintonApp.Domain.Aggregates.Awards;
using BadmintonApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BadmintonApp.Infrastructure.Persistence.Repositories;

public sealed class PlayerAwardRepository(AppDbContext context) : IPlayerAwardRepository
{
    public async Task<IReadOnlyList<PlayerAward>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default) =>
        await context.PlayerAwards
            .Where(a => a.ReferenceEventId == eventId && a.Type == AwardType.PlayerOfEvent)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PlayerAward>> GetWeeklyByGroupAsync(Guid groupId, int weekNumber, int year, CancellationToken cancellationToken = default) =>
        await context.PlayerAwards
            .Where(a => a.GroupId == groupId && a.Type == AwardType.PlayerOfWeek
                        && a.WeekNumber == weekNumber && a.Year == year)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(PlayerAward award, CancellationToken cancellationToken = default) =>
        await context.PlayerAwards.AddAsync(award, cancellationToken);

    public async Task DeleteByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await context.PlayerAwards.Where(a => a.UserId == userId).ExecuteDeleteAsync(cancellationToken);
}
