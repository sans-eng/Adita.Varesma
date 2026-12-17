using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed class UpdateCommitteeMemberCommandValidator : AbstractValidator<UpdateCommitteeMemberCommand>
{
    #region Constructors

    public UpdateCommitteeMemberCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.CommitteeMemberIdIsRequired);

        RuleFor(x => x.Position)
            .NotEmpty().WithMessage(ValidationMessages.PositionIsRequired)
            .MaximumLength(100).WithMessage(ValidationMessages.PositionExceedMaxLength);

        RuleFor(x => x.Period)
            .NotEmpty().WithMessage(ValidationMessages.PeriodIsRequired)
            .MaximumLength(50).WithMessage(ValidationMessages.PeriodExceedMaxLength);
    }

    #endregion Constructors
}