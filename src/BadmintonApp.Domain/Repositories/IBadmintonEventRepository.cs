using BadmintonApp.Domain.Aggregates.Events;

namespace BadmintonApp.Domain.Repositories;

public interface IBadmintonEventRepository
{
    Task<BadmintonEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BadmintonEvent>> GetByGroupIdAsync(Guid groupId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BadmintonEvent>> GetCompletedByGroupIdInWeekAsync(Guid groupId, int weekNumber, int year, CancellationToken cancellationToken = default);
    Task AddAsync(BadmintonEvent badmintonEvent, CancellationToken cancellationToken = default);
    Task UpdateAsync(BadmintonEvent badmintonEvent, CancellationToken cancellationToken = default);
    Task RemoveParticipantFromAllEventsAsync(Guid userId, CancellationToken cancellationToken = default);
}
