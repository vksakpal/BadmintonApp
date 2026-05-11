using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Application.Features.Groups.Commands.CreateGroup;
using BadmintonApp.Domain.Aggregates.Groups;
using BadmintonApp.Domain.Repositories;
using FluentAssertions;
using NSubstitute;

namespace BadmintonApp.Application.Tests.Features.Groups;

public sealed class CreateGroupCommandHandlerTests
{
    private readonly IGroupRepository _groupRepository = Substitute.For<IGroupRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private readonly CreateGroupCommandHandler _handler;

    public CreateGroupCommandHandlerTests()
    {
        _currentUser.UserId.Returns(Guid.NewGuid());
        _handler = new CreateGroupCommandHandler(_groupRepository, _unitOfWork, _currentUser);
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldCreateGroupAndReturnId()
    {
        var command = new CreateGroupCommand("Test Group", "A test group");

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();
        await _groupRepository.Received(1).AddAsync(Arg.Any<Group>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
