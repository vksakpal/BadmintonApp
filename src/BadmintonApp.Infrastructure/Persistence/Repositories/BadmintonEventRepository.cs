using System.Globalization;
using BadmintonApp.Domain.Aggregates.Events;
using BadmintonApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BadmintonApp.Infrastructure.Persistence.Repositories;

public sealed class BadmintonEventRepository(AppDbContext context) : IBadmintonEventRepository
{
    public Task<BadmintonEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.BadmintonEvents.Include(e => e.Participants).FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<IReadOnlyList<BadmintonEvent>> GetByGroupIdAsync(Guid groupId, CancellationToken cancellationToken = default) =>
        await context.BadmintonEvents
            .Include(e => e.Participants)
            .Where(e => e.GroupId == groupId)
            .OrderByDescending(e => e.ScheduledAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BadmintonEvent>> GetCompletedByGroupIdInWeekAsync(
        Guid groupId, int weekNumber, int year, CancellationToken cancellationToken = default)
    {
        var calendar = CultureInfo.CurrentCulture.Calendar;
        return await context.BadmintonEvents
            .Include(e => e.Participants)
            .Where(e => e.GroupId == groupId && e.IsCompleted)
            .ToListAsync(cancellationToken)
            .ContinueWith(t => (IReadOnlyList<BadmintonEvent>)t.Result
                .Where(e => calendar.GetWeekOfYear(e.ScheduledAt, CalendarWeekRule.FirstDay, DayOfWeek.Monday) == weekNumber
                            && e.ScheduledAt.Year == year)
                .ToList(), cancellationToken);
    }

    public async Task AddAsync(BadmintonEvent badmintonEvent, CancellationToken cancellationToken = default) =>
        await context.BadmintonEvents.AddAsync(badmintonEvent, cancellationToken);

    public Task UpdateAsync(BadmintonEvent badmintonEvent, CancellationToken cancellationToken = default)
    {
        context.BadmintonEvents.Update(badmintonEvent);
        return Task.CompletedTask;
    }

    public async Task RemoveParticipantFromAllEventsAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await context.Participants.Where(p => p.UserId == userId).ExecuteDeleteAsync(cancellationToken);
}
