using MediatR;

namespace BadmintonApp.Application.Features.Groups.Commands.CreateGroup;

public sealed record CreateGroupCommand(string Name, string? Description) : IRequest<Guid>;
