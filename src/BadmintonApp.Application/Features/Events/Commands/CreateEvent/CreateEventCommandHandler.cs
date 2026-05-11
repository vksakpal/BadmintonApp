using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Aggregates.Events;
using BadmintonApp.Domain.Exceptions;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Events.Commands.CreateEvent;

public sealed class CreateEventCommandHandler(
    IBadmintonEventRepository eventRepository,
    IGroupRepository groupRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<CreateEventCommand, Guid>
{
    public async Task<Guid> Handle(CreateEventCommand request, CancellationToken cancellationToken)
    {
        var group = await groupRepository.GetByIdAsync(request.GroupId, cancellationToken)
            ?? throw new KeyNotFoundException($"Group {request.GroupId} not found.");

        if (!group.IsMember(currentUser.UserId))
            throw new DomainException("Only group members can create events.");

        var badmintonEvent = BadmintonEvent.Create(
            request.GroupId,
            request.Title,
            request.Location,
            request.ScheduledAt,
            currentUser.UserId);

        await eventRepository.AddAsync(badmintonEvent, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return badmintonEvent.Id;
    }
}
