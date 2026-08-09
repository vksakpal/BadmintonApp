using BadmintonApp.Domain.Aggregates.Awards;

namespace BadmintonApp.Domain.Repositories;

public interface IPlayerAwardRepository
{
    Task<IReadOnlyList<PlayerAward>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PlayerAward>> GetWeeklyByGroupAsync(Guid groupId, int weekNumber, int year, CancellationToken cancellationToken = default);
    Task AddAsync(PlayerAward award, CancellationToken cancellationToken = default);
    Task DeleteByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
