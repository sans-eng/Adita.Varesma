using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class ClosePollCommandValidator : AbstractValidator<ClosePollCommand>
{
    #region Constructors

    public ClosePollCommandValidator()
    {
        RuleFor(x => x.PollId)
            .NotEmpty().WithMessage(ValidationMessages.PollIdIsRequired);
    }

    #endregion Constructors
}