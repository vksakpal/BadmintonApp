using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Auth.Commands.Login;

public sealed class LoginCommandHandler(
    IIdentityService identityService,
    IUserRepository userRepository,
    IJwtService jwtService) : IRequestHandler<LoginCommand, LoginResult>
{
    public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var valid = await identityService.CheckPasswordAsync(request.Email, request.Password, cancellationToken);
        if (!valid)
            throw new UnauthorizedAccessException("Invalid email or password.");

        var userId = await identityService.GetUserIdByEmailAsync(request.Email, cancellationToken)
            ?? throw new UnauthorizedAccessException("User not found.");

        var user = await userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new UnauthorizedAccessException("User profile not found.");

        var token = jwtService.GenerateToken(userId, request.Email, user.Username);
        return new LoginResult(userId, user.Username, token);
    }
}
