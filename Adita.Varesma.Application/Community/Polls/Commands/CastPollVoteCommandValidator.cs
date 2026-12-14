using FluentValidation;

namespace Adita.Varesma.Application.Community.Polls.Commands;

public sealed class CastPollVoteCommandValidator : AbstractValidator<CastPollVoteCommand>
{
    #region Constructors

    public CastPollVoteCommandValidator()
    {
        RuleFor(x => x.PollId)
            .NotEmpty().WithMessage("ID polling wajib diisi.");

        RuleFor(x => x.SelectedOptionIds)
            .NotEmpty().WithMessage("Minimal harus memilih 1 opsi.");

        RuleForEach(x => x.SelectedOptionIds)
            .NotEmpty().WithMessage("ID opsi polling tidak valid.");
    }

    #endregion Constructors
}