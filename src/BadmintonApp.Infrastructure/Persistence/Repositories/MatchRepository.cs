using BadmintonApp.Domain.Aggregates.Matches;
using BadmintonApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BadmintonApp.Infrastructure.Persistence.Repositories;

public sealed class MatchRepository(AppDbContext context) : IMatchRepository
{
    public Task<Match?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Matches
            .Include(m => m.Teams)
            .Include(m => m.Sets)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Match>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default) =>
        await context.Matches
            .Include(m => m.Teams)
            .Include(m => m.Sets)
            .Where(m => m.BadmintonEventId == eventId)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Match match, CancellationToken cancellationToken = default) =>
        await context.Matches.AddAsync(match, cancellationToken);

    public Task UpdateAsync(Match match, CancellationToken cancellationToken = default)
    {
        context.Matches.Update(match);
        return Task.CompletedTask;
    }

    public async Task RemoveFromAllMatchTeamsAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await context.MatchTeams.Where(t => t.UserId == userId).ExecuteDeleteAsync(cancellationToken);
}
