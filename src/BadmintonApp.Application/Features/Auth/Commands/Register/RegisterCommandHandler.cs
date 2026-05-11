using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Aggregates.Users;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Auth.Commands.Register;

public sealed class RegisterCommandHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IJwtService jwtService,
    IIdentityService identityService) : IRequestHandler<RegisterCommand, RegisterResult>
{
    public async Task<RegisterResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var (userId, _) = await identityService.CreateUserAsync(request.Username, request.Email, request.Password, cancellationToken);

        var user = User.Create(userId, request.Username, request.Email);
        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var token = jwtService.GenerateToken(userId, request.Email, request.Username);
        return new RegisterResult(userId, token);
    }
}
