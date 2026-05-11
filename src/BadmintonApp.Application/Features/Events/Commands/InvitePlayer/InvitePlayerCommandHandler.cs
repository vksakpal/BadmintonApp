using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Exceptions;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Events.Commands.InvitePlayer;

public sealed class InvitePlayerCommandHandler(
    IBadmintonEventRepository eventRepository,
    IGroupRepository groupRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<InvitePlayerCommand>
{
    public async Task Handle(InvitePlayerCommand request, CancellationToken cancellationToken)
    {
        var badmintonEvent = await eventRepository.GetByIdAsync(request.EventId, cancellationToken)
            ?? throw new KeyNotFoundException($"Event {request.EventId} not found.");

        if (!badmintonEvent.IsParticipant(currentUser.UserId))
            throw new DomainException("Only event participants can invite players.");

        var group = await groupRepository.GetByIdAsync(badmintonEvent.GroupId, cancellationToken)
            ?? throw new KeyNotFoundException($"Group not found.");

        if (!group.IsMember(request.UserId))
            throw new DomainException("Invited player must be a group member.");

        badmintonEvent.InvitePlayer(request.UserId);
        await eventRepository.UpdateAsync(badmintonEvent, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
