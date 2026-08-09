namespace BadmintonApp.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<(Guid UserId, string NormalizedEmail)> CreateUserAsync(string username, string email, string password, CancellationToken cancellationToken = default);
    Task<bool> CheckPasswordAsync(string email, string password, CancellationToken cancellationToken = default);
    Task<Guid?> GetUserIdByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task DeleteUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
