using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class AddPollOptionCommandValidator : AbstractValidator<AddPollOptionCommand>
{
    #region Constructors

    public AddPollOptionCommandValidator()
    {
        RuleFor(x => x.PollId)
            .NotEmpty().WithMessage(ValidationMessages.PollIdIsRequired);

        RuleFor(x => x.Label)
            .NotEmpty().WithMessage(ValidationMessages.PollOptionTextIsRequired)
            .MaximumLength(150).WithMessage(ValidationMessages.PollOptionTextExceedMaxLength);
    }

    #endregion Constructors
}