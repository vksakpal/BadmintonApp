using Microsoft.AspNetCore.Identity;

namespace BadmintonApp.Infrastructure.Identity;

public sealed class AppUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = default!;
}
