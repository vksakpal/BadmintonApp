using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Exceptions;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Matches.Commands.CompleteMatch;

public sealed class CompleteMatchCommandHandler(
    IMatchRepository matchRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<CompleteMatchCommand>
{
    public async Task Handle(CompleteMatchCommand request, CancellationToken cancellationToken)
    {
        var match = await matchRepository.GetByIdAsync(request.MatchId, cancellationToken)
            ?? throw new KeyNotFoundException($"Match {request.MatchId} not found.");

        var isPlayer = match.Teams.Any(t => t.UserId == currentUser.UserId);
        if (!isPlayer)
            throw new DomainException("Only match players can complete the match.");

        match.Complete();
        await matchRepository.UpdateAsync(match, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
