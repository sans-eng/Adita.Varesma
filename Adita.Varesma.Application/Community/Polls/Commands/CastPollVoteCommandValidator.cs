using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class CastPollVoteCommandValidator : AbstractValidator<CastPollVoteCommand>
{
    #region Constructors

    public CastPollVoteCommandValidator()
    {
        RuleFor(x => x.PollId)
            .NotEmpty().WithMessage(ValidationMessages.PollIdIsRequired);

        RuleFor(x => x.SelectedOptionIds)
            .NotEmpty().WithMessage(ValidationMessages.PollOptionSelectionIsRequired);

        RuleForEach(x => x.SelectedOptionIds)
            .NotEmpty().WithMessage(ValidationMessages.InvalidPollOptionId);
    }

    #endregion Constructors
}