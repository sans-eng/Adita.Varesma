using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Requests;

public sealed class ExistsCommitteeMemberInPeriodRequestValidator : AbstractValidator<ExistsCommitteeMemberInPeriodRequest>
{
    #region Constructors

    public ExistsCommitteeMemberInPeriodRequestValidator()
    {
        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage(ValidationMessages.ResidentIdIsRequired);

        RuleFor(x => x.Period)
            .NotEmpty().WithMessage(ValidationMessages.PeriodIsRequired)
            .MaximumLength(50).WithMessage(ValidationMessages.PeriodExceedMaxLength);

        RuleFor(x => x.ExcludeId)
            .NotEqual(Guid.Empty)
            .When(x => x.ExcludeId.HasValue)
            .WithMessage(ValidationMessages.InvalidId);
    }

    #endregion Constructors
}
