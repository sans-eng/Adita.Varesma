using FluentValidation;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class OpenPollCommandValidator : AbstractValidator<OpenPollCommand>
{
    #region Constructors

    public OpenPollCommandValidator()
    {
        RuleFor(x => x.PollId)
            .NotEmpty().WithMessage("ID polling wajib diisi.");
    }

    #endregion Constructors
}