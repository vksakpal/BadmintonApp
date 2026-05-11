using System.Security.Claims;
using BadmintonApp.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace BadmintonApp.API.Common;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid UserId =>
        Guid.Parse(httpContextAccessor.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public string Email =>
        httpContextAccessor.HttpContext!.User.FindFirstValue(ClaimTypes.Email)!;
}
