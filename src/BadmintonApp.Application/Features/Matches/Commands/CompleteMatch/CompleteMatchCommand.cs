using MediatR;

namespace BadmintonApp.Application.Features.Matches.Commands.CompleteMatch;

public sealed record CompleteMatchCommand(Guid MatchId) : IRequest;
