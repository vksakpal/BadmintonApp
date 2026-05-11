using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Awards.Queries.GetPlayerOfWeek;

public sealed class GetPlayerOfWeekQueryHandler(
    IPlayerAwardRepository awardRepository,
    IUserRepository userRepository) : IRequestHandler<GetPlayerOfWeekQuery, PlayerOfWeekDto?>
{
    public async Task<PlayerOfWeekDto?> Handle(GetPlayerOfWeekQuery request, CancellationToken cancellationToken)
    {
        var awards = await awardRepository.GetWeeklyByGroupAsync(request.GroupId, request.WeekNumber, request.Year, cancellationToken);
        var top = awards.OrderByDescending(a => a.Wins).ThenByDescending(a => a.TotalMatches).FirstOrDefault();
        if (top is null) return null;

        var user = await userRepository.GetByIdAsync(top.UserId, cancellationToken);
        return new PlayerOfWeekDto(top.UserId, user?.Username ?? "Unknown", top.Wins, top.TotalMatches, request.WeekNumber, request.Year);
    }
}
