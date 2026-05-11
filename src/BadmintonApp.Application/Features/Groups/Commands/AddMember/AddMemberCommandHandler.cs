using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Groups.Commands.AddMember;

public sealed class AddMemberCommandHandler(
    IGroupRepository groupRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<AddMemberCommand>
{
    public async Task Handle(AddMemberCommand request, CancellationToken cancellationToken)
    {
        var group = await groupRepository.GetByIdAsync(request.GroupId, cancellationToken)
            ?? throw new KeyNotFoundException($"Group {request.GroupId} not found.");

        group.AddMember(currentUser.UserId, request.UserId);
        await groupRepository.UpdateAsync(group, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
