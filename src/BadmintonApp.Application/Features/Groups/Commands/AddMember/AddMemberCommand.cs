using MediatR;

namespace BadmintonApp.Application.Features.Groups.Commands.AddMember;

public sealed record AddMemberCommand(Guid GroupId, Guid UserId) : IRequest;
