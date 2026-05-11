using BadmintonApp.Domain.Aggregates.Groups.Events;
using BadmintonApp.Domain.Common;
using BadmintonApp.Domain.Exceptions;

namespace BadmintonApp.Domain.Aggregates.Groups;

public sealed class Group : AggregateRoot
{
    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public Guid CreatedBy { get; private set; }

    private readonly List<GroupMember> _members = [];
    public IReadOnlyList<GroupMember> Members => _members.AsReadOnly();

    private Group() { }

    public static Group Create(string name, string? description, Guid createdBy)
    {
        var group = new Group
        {
            Name = name,
            Description = description,
            CreatedBy = createdBy
        };
        var adminMember = GroupMember.Create(group.Id, createdBy, GroupRole.Admin);
        group._members.Add(adminMember);
        group.RaiseDomainEvent(new GroupCreatedEvent(group.Id, name, createdBy));
        return group;
    }

    public void AddMember(Guid requesterId, Guid userId)
    {
        EnsureIsAdmin(requesterId);

        if (_members.Any(m => m.UserId == userId))
            throw new DomainException("User is already a member of this group.");

        var member = GroupMember.Create(Id, userId, GroupRole.Member);
        _members.Add(member);
        RaiseDomainEvent(new MemberAddedToGroupEvent(Id, userId, GroupRole.Member));
    }

    public void PromoteToAdmin(Guid requesterId, Guid userId)
    {
        EnsureIsAdmin(requesterId);
        var member = GetMember(userId);
        member.PromoteToAdmin();
        SetUpdatedAt();
    }

    public void DemoteToMember(Guid requesterId, Guid userId)
    {
        EnsureIsAdmin(requesterId);
        if (userId == CreatedBy)
            throw new DomainException("Cannot demote the group creator.");
        var member = GetMember(userId);
        member.DemoteToMember();
        SetUpdatedAt();
    }

    public bool IsMember(Guid userId) => _members.Any(m => m.UserId == userId);

    public bool IsAdmin(Guid userId) => _members.Any(m => m.UserId == userId && m.Role == GroupRole.Admin);

    private void EnsureIsAdmin(Guid userId)
    {
        if (!IsAdmin(userId))
            throw new DomainException("Only group admins can perform this action.");
    }

    private GroupMember GetMember(Guid userId) =>
        _members.FirstOrDefault(m => m.UserId == userId)
        ?? throw new DomainException("User is not a member of this group.");
}
