using MediatR;

namespace BadmintonApp.Application.Features.Groups.Queries.GetMyGroups;

public sealed record GetMyGroupsQuery : IRequest<IReadOnlyList<GroupDto>>;

public sealed record GroupDto(Guid Id, string Name, string? Description, Guid CreatedBy, DateTime CreatedAt);
