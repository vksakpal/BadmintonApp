using MediatR;

namespace BadmintonApp.Application.Features.Awards.Queries.GetPlayerOfWeek;

public sealed record GetPlayerOfWeekQuery(Guid GroupId, int WeekNumber, int Year) : IRequest<PlayerOfWeekDto?>;

public sealed record PlayerOfWeekDto(Guid UserId, string Username, int Wins, int TotalMatches, int WeekNumber, int Year);
