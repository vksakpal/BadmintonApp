using MediatR;

namespace BadmintonApp.Application.Features.Matches.Commands.UpdateScore;

public sealed record UpdateScoreCommand(Guid MatchId, int SetNumber, int TeamAScore, int TeamBScore) : IRequest;
