using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Groups.Queries.GetMyGroups;

public sealed class GetMyGroupsQueryHandler(
    IGroupRepository groupRepository,
    ICurrentUser currentUser) : IRequestHandler<GetMyGroupsQuery, IReadOnlyList<GroupDto>>
{
    public async Task<IReadOnlyList<GroupDto>> Handle(GetMyGroupsQuery request, CancellationToken cancellationToken)
    {
        var groups = await groupRepository.GetByUserIdAsync(currentUser.UserId, cancellationToken);
        return groups.Select(g => new GroupDto(g.Id, g.Name, g.Description, g.CreatedBy, g.CreatedAt)).ToList();
    }
}
