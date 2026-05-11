using BadmintonApp.Domain.Aggregates.Matches;
using BadmintonApp.Domain.Exceptions;
using FluentAssertions;

namespace BadmintonApp.Domain.Tests.Aggregates.Matches;

public sealed class ScoreTests
{
    [Theory]
    [InlineData(21, 19, true)]
    [InlineData(21, 20, false)]
    [InlineData(22, 20, true)]
    [InlineData(10, 5, false)]
    public void HasWinner_ShouldReturnCorrectResult(int teamA, int teamB, bool expected)
    {
        var score = new Score(teamA, teamB);
        score.HasWinner().Should().Be(expected);
    }

    [Fact]
    public void Score_NegativeValue_ShouldThrow()
    {
        var act = () => new Score(-1, 0);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void WinnerId_ShouldReturnTeamAId_WhenTeamAWins()
    {
        var teamAId = Guid.NewGuid();
        var teamBId = Guid.NewGuid();
        var score = new Score(21, 15);

        score.WinnerId(teamAId, teamBId).Should().Be(teamAId);
    }
}
