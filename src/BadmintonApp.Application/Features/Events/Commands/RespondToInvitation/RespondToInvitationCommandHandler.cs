using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Events.Commands.RespondToInvitation;

public sealed class RespondToInvitationCommandHandler(
    IBadmintonEventRepository eventRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<RespondToInvitationCommand>
{
    public async Task Handle(RespondToInvitationCommand request, CancellationToken cancellationToken)
    {
        var badmintonEvent = await eventRepository.GetByIdAsync(request.EventId, cancellationToken)
            ?? throw new KeyNotFoundException($"Event {request.EventId} not found.");

        if (request.Accept)
            badmintonEvent.AcceptInvitation(currentUser.UserId);
        else
            badmintonEvent.DeclineInvitation(currentUser.UserId);

        await eventRepository.UpdateAsync(badmintonEvent, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
