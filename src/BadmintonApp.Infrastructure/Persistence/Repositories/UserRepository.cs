using BadmintonApp.Domain.Aggregates.Users;
using BadmintonApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BadmintonApp.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(AppDbContext context) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.BadmintonUsers.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        context.BadmintonUsers.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default) =>
        await context.BadmintonUsers.AddAsync(user, cancellationToken);

    public Task DeleteAsync(User user, CancellationToken cancellationToken = default)
    {
        context.BadmintonUsers.Remove(user);
        return Task.CompletedTask;
    }
}
