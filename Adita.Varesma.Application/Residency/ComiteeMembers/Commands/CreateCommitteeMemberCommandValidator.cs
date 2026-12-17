using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Commands;

public sealed class CreateCommitteeMemberCommandValidator : AbstractValidator<CreateCommitteeMemberCommand>
{
    #region Constructors

    public CreateCommitteeMemberCommandValidator()
    {
        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage(ValidationMessages.ResidentIdIsRequired);

        RuleFor(x => x.Position)
            .NotEmpty().WithMessage(ValidationMessages.PositionIsRequired)
            .MaximumLength(100).WithMessage(ValidationMessages.PositionExceedMaxLength);

        RuleFor(x => x.Period)
            .NotEmpty().WithMessage(ValidationMessages.PeriodIsRequired)
            .MaximumLength(50).WithMessage(ValidationMessages.PeriodExceedMaxLength);
    }

    #endregion Constructors
}