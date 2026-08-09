using BadmintonApp.Domain.Aggregates.Matches;

namespace BadmintonApp.Domain.Repositories;

public interface IMatchRepository
{
    Task<Match?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Match>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task AddAsync(Match match, CancellationToken cancellationToken = default);
    Task UpdateAsync(Match match, CancellationToken cancellationToken = default);
    Task RemoveFromAllMatchTeamsAsync(Guid userId, CancellationToken cancellationToken = default);
}
