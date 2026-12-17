using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed class SetCommitteeMemberActiveStatusCommandValidator : AbstractValidator<SetCommitteeMemberActiveStatusCommand>
{
    #region Constructors

    public SetCommitteeMemberActiveStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.CommitteeMemberIdIsRequired);
    }

    #endregion Constructors
}