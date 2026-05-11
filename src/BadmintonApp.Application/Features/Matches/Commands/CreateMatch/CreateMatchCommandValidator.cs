using FluentValidation;

namespace BadmintonApp.Application.Features.Matches.Commands.CreateMatch;

public sealed class CreateMatchCommandValidator : AbstractValidator<CreateMatchCommand>
{
    public CreateMatchCommandValidator()
    {
        RuleFor(x => x.EventId).NotEmpty();
        RuleFor(x => x.TeamAPlayerIds).NotEmpty().WithMessage("Team A must have at least one player.");
        RuleFor(x => x.TeamBPlayerIds).NotEmpty().WithMessage("Team B must have at least one player.");
    }
}
