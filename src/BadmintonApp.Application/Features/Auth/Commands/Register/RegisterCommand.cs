using MediatR;

namespace BadmintonApp.Application.Features.Auth.Commands.Register;

public sealed record RegisterCommand(string Username, string Email, string Password) : IRequest<RegisterResult>;

public sealed record RegisterResult(Guid UserId, string Token);
