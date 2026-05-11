using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Repositories;
using MediatR;

namespace BadmintonApp.Application.Features.Groups.Commands.PromoteToAdmin;

public sealed class PromoteToAdminCommandHandler(
    IGroupRepository groupRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<PromoteToAdminCommand>
{
    public async Task Handle(PromoteToAdminCommand request, CancellationToken cancellationToken)
    {
        var group = await groupRepository.GetByIdAsync(request.GroupId, cancellationToken)
            ?? throw new KeyNotFoundException($"Group {request.GroupId} not found.");

        group.PromoteToAdmin(currentUser.UserId, request.UserId);
        await groupRepository.UpdateAsync(group, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
