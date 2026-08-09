using BadmintonApp.Domain.Aggregates.Groups;
using BadmintonApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BadmintonApp.Infrastructure.Persistence.Repositories;

public sealed class GroupRepository(AppDbContext context) : IGroupRepository
{
    public Task<Group?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Groups.Include(g => g.Members).FirstOrDefaultAsync(g => g.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Group>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var groupIds = await context.GroupMembers
            .Where(m => m.UserId == userId)
            .Select(m => m.GroupId)
            .ToListAsync(cancellationToken);

        return await context.Groups
            .Include(g => g.Members)
            .Where(g => groupIds.Contains(g.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Group group, CancellationToken cancellationToken = default) =>
        await context.Groups.AddAsync(group, cancellationToken);

    public async Task<IReadOnlyList<Guid>> GetAllGroupIdsAsync(CancellationToken cancellationToken = default) =>
        await context.Groups.Select(g => g.Id).ToListAsync(cancellationToken);

    public Task UpdateAsync(Group group, CancellationToken cancellationToken = default)
    {
        context.Groups.Update(group);
        return Task.CompletedTask;
    }

    public async Task RemoveMemberFromAllGroupsAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await context.GroupMembers.Where(m => m.UserId == userId).ExecuteDeleteAsync(cancellationToken);
}
