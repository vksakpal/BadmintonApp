using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Aggregates.Matches;
using BadmintonApp.Domain.Exceptions;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Matches.Commands.CreateMatch;

public sealed class CreateMatchCommandHandler(
    IMatchRepository matchRepository,
    IBadmintonEventRepository eventRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<CreateMatchCommand, Guid>
{
    public async Task<Guid> Handle(CreateMatchCommand request, CancellationToken cancellationToken)
    {
        var badmintonEvent = await eventRepository.GetByIdAsync(request.EventId, cancellationToken)
            ?? throw new KeyNotFoundException($"Event {request.EventId} not found.");

        if (!badmintonEvent.IsParticipant(currentUser.UserId))
            throw new DomainException("Only event participants can create matches.");

        var allPlayers = request.TeamAPlayerIds.Concat(request.TeamBPlayerIds).ToList();
        foreach (var playerId in allPlayers)
        {
            if (!badmintonEvent.IsParticipant(playerId))
                throw new DomainException($"Player {playerId} is not an accepted participant of this event.");
        }

        var match = Match.Create(request.EventId, currentUser.UserId, request.TeamAPlayerIds, request.TeamBPlayerIds);
        await matchRepository.AddAsync(match, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return match.Id;
    }
}
