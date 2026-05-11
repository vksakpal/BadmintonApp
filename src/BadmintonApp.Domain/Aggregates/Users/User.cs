using BadmintonApp.Domain.Aggregates.Users.Events;
using BadmintonApp.Domain.Common;

namespace BadmintonApp.Domain.Aggregates.Users;

public sealed class User : AggregateRoot
{
    public string Username { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string? AvatarUrl { get; private set; }

    private User() { }

    public static User Create(Guid id, string username, string email)
    {
        var user = new User
        {
            Id = id,
            Username = username,
            Email = email
        };
        user.RaiseDomainEvent(new UserRegisteredEvent(id, username, email));
        return user;
    }

    public void UpdateProfile(string username, string? avatarUrl)
    {
        Username = username;
        AvatarUrl = avatarUrl;
        SetUpdatedAt();
    }
}
