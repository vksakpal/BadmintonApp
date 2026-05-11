using BadmintonApp.Domain.Common;

namespace BadmintonApp.Domain.Aggregates.Groups;

public sealed class GroupMember : BaseEntity
{
    public Guid GroupId { get; private set; }
    public Guid UserId { get; private set; }
    public GroupRole Role { get; private set; }

    private GroupMember() { }

    internal static GroupMember Create(Guid groupId, Guid userId, GroupRole role) =>
        new() { GroupId = groupId, UserId = userId, Role = role };

    internal void PromoteToAdmin()
    {
        Role = GroupRole.Admin;
        SetUpdatedAt();
    }

    internal void DemoteToMember()
    {
        Role = GroupRole.Member;
        SetUpdatedAt();
    }
}
