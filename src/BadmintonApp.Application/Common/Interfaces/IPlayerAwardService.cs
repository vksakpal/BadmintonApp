namespace BadmintonApp.Application.Common.Interfaces;

public interface IPlayerAwardService
{
    Task ComputeAndSavePlayerOfEventAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task ComputeAndSavePlayerOfWeekAsync(Guid groupId, int weekNumber, int year, CancellationToken cancellationToken = default);
}
