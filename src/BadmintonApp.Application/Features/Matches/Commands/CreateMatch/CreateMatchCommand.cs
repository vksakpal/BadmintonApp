using MediatR;

namespace BadmintonApp.Application.Features.Matches.Commands.CreateMatch;

public sealed record CreateMatchCommand(
    Guid EventId,
    IReadOnlyList<Guid> TeamAPlayerIds,
    IReadOnlyList<Guid> TeamBPlayerIds) : IRequest<Guid>;
