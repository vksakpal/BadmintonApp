using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Matches.Queries.GetEventMatches;

public sealed class GetEventMatchesQueryHandler(
    IMatchRepository matchRepository) : IRequestHandler<GetEventMatchesQuery, IReadOnlyList<MatchDto>>
{
    public async Task<IReadOnlyList<MatchDto>> Handle(GetEventMatchesQuery request, CancellationToken cancellationToken)
    {
        var matches = await matchRepository.GetByEventIdAsync(request.EventId, cancellationToken);
        return matches.Select(m => new MatchDto(
            m.Id,
            m.BadmintonEventId,
            m.Status,
            m.Teams.Select(t => new TeamPlayerDto(t.UserId, t.Team)).ToList(),
            m.Sets.Select(s => new SetScoreDto(s.SetNumber, s.Score.TeamA, s.Score.TeamB)).ToList()
        )).ToList();
    }
}
