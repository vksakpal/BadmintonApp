using MediatR;

namespace BadmintonApp.Application.Features.Auth.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<LoginResult>;

public sealed record LoginResult(Guid UserId, string Username, string Token);
