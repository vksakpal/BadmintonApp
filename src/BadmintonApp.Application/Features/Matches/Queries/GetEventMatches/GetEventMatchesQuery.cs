using BadmintonApp.Domain.Aggregates.Matches;
using MediatR;

namespace BadmintonApp.Application.Features.Matches.Queries.GetEventMatches;

public sealed record GetEventMatchesQuery(Guid EventId) : IRequest<IReadOnlyList<MatchDto>>;

public sealed record MatchDto(
    Guid Id,
    Guid EventId,
    MatchStatus Status,
    IReadOnlyList<TeamPlayerDto> Teams,
    IReadOnlyList<SetScoreDto> Sets);

public sealed record TeamPlayerDto(Guid UserId, char Team);
public sealed record SetScoreDto(int SetNumber, int TeamAScore, int TeamBScore);
