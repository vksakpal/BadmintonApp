using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Auth.Commands.DeleteAccount;

public sealed class DeleteAccountCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IGroupRepository groupRepository,
    IBadmintonEventRepository eventRepository,
    IMatchRepository matchRepository,
    IPlayerAwardRepository playerAwardRepository,
    IIdentityService identityService,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteAccountCommand>
{
    public async Task Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        var user = await userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        await groupRepository.RemoveMemberFromAllGroupsAsync(userId, cancellationToken);
        await eventRepository.RemoveParticipantFromAllEventsAsync(userId, cancellationToken);
        await matchRepository.RemoveFromAllMatchTeamsAsync(userId, cancellationToken);
        await playerAwardRepository.DeleteByUserIdAsync(userId, cancellationToken);

        await userRepository.DeleteAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await identityService.DeleteUserAsync(userId, cancellationToken);
    }
}
