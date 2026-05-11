using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Events.Commands.CompleteEvent;

public sealed class CompleteEventCommandHandler(
    IBadmintonEventRepository eventRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IPlayerAwardService playerAwardService) : IRequestHandler<CompleteEventCommand>
{
    public async Task Handle(CompleteEventCommand request, CancellationToken cancellationToken)
    {
        var badmintonEvent = await eventRepository.GetByIdAsync(request.EventId, cancellationToken)
            ?? throw new KeyNotFoundException($"Event {request.EventId} not found.");

        if (badmintonEvent.CreatedBy != currentUser.UserId)
            throw new UnauthorizedAccessException("Only the event creator can complete the event.");

        badmintonEvent.Complete();
        await eventRepository.UpdateAsync(badmintonEvent, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await playerAwardService.ComputeAndSavePlayerOfEventAsync(request.EventId, cancellationToken);
    }
}
