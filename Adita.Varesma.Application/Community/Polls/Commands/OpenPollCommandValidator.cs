using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class OpenPollCommandValidator : AbstractValidator<OpenPollCommand>
{
    #region Constructors

    public OpenPollCommandValidator()
    {
        RuleFor(x => x.PollId)
            .NotEmpty().WithMessage(ValidationMessages.PollIdIsRequired);
    }

    #endregion Constructors
}