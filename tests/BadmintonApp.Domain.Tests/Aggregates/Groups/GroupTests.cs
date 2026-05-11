using BadmintonApp.Domain.Aggregates.Groups;
using BadmintonApp.Domain.Exceptions;
using FluentAssertions;

namespace BadmintonApp.Domain.Tests.Aggregates.Groups;

public sealed class GroupTests
{
    [Fact]
    public void Create_ShouldMakeCreatorAdmin()
    {
        var creatorId = Guid.NewGuid();
        var group = Group.Create("Shuttle Kings", null, creatorId);

        group.Members.Should().HaveCount(1);
        group.IsAdmin(creatorId).Should().BeTrue();
        group.DomainEvents.Should().HaveCount(1);
    }

    [Fact]
    public void AddMember_ByAdmin_ShouldAddMember()
    {
        var adminId = Guid.NewGuid();
        var memberId = Guid.NewGuid();
        var group = Group.Create("Shuttle Kings", null, adminId);

        group.AddMember(adminId, memberId);

        group.Members.Should().HaveCount(2);
        group.IsMember(memberId).Should().BeTrue();
    }

    [Fact]
    public void AddMember_ByNonAdmin_ShouldThrow()
    {
        var adminId = Guid.NewGuid();
        var nonAdminId = Guid.NewGuid();
        var group = Group.Create("Shuttle Kings", null, adminId);
        group.AddMember(adminId, nonAdminId);

        var act = () => group.AddMember(nonAdminId, Guid.NewGuid());

        act.Should().Throw<DomainException>().WithMessage("*admin*");
    }

    [Fact]
    public void AddMember_DuplicateMember_ShouldThrow()
    {
        var adminId = Guid.NewGuid();
        var memberId = Guid.NewGuid();
        var group = Group.Create("Shuttle Kings", null, adminId);
        group.AddMember(adminId, memberId);

        var act = () => group.AddMember(adminId, memberId);

        act.Should().Throw<DomainException>().WithMessage("*already*");
    }

    [Fact]
    public void PromoteToAdmin_ShouldChangeRole()
    {
        var adminId = Guid.NewGuid();
        var memberId = Guid.NewGuid();
        var group = Group.Create("Shuttle Kings", null, adminId);
        group.AddMember(adminId, memberId);

        group.PromoteToAdmin(adminId, memberId);

        group.IsAdmin(memberId).Should().BeTrue();
    }

    [Fact]
    public void DemoteCreator_ShouldThrow()
    {
        var adminId = Guid.NewGuid();
        var secondAdminId = Guid.NewGuid();
        var group = Group.Create("Shuttle Kings", null, adminId);
        group.AddMember(adminId, secondAdminId);
        group.PromoteToAdmin(adminId, secondAdminId);

        var act = () => group.DemoteToMember(secondAdminId, adminId);

        act.Should().Throw<DomainException>().WithMessage("*creator*");
    }
}
