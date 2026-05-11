using MediatR;

namespace BadmintonApp.Application.Features.Groups.Commands.PromoteToAdmin;

public sealed record PromoteToAdminCommand(Guid GroupId, Guid UserId) : IRequest;
