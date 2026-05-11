using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Exceptions;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Matches.Commands.UpdateScore;

public sealed class UpdateScoreCommandHandler(
    IMatchRepository matchRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<UpdateScoreCommand>
{
    public async Task Handle(UpdateScoreCommand request, CancellationToken cancellationToken)
    {
        var match = await matchRepository.GetByIdAsync(request.MatchId, cancellationToken)
            ?? throw new KeyNotFoundException($"Match {request.MatchId} not found.");

        var isPlayer = match.Teams.Any(t => t.UserId == currentUser.UserId);
        if (!isPlayer)
            throw new DomainException("Only match players can update the score.");

        match.UpdateSetScore(request.SetNumber, request.TeamAScore, request.TeamBScore);
        await matchRepository.UpdateAsync(match, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
