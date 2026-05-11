using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Aggregates.Groups;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Groups.Commands.CreateGroup;

public sealed class CreateGroupCommandHandler(
    IGroupRepository groupRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<CreateGroupCommand, Guid>
{
    public async Task<Guid> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
    {
        var group = Group.Create(request.Name, request.Description, currentUser.UserId);
        await groupRepository.AddAsync(group, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return group.Id;
    }
}
