using FluentValidation;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class ClosePollCommandValidator : AbstractValidator<ClosePollCommand>
{
    #region Constructors

    public ClosePollCommandValidator()
    {
        RuleFor(x => x.PollId)
            .NotEmpty().WithMessage("ID polling wajib diisi.");
    }

    #endregion Constructors
}