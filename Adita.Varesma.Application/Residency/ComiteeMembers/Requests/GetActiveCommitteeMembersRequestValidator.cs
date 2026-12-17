using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Requests;

public sealed class GetActiveCommitteeMembersRequestValidator : AbstractValidator<GetActiveCommitteeMembersRequest>
{
    #region Constructors

    public GetActiveCommitteeMembersRequestValidator()
    {
        RuleFor(x => x.Period)
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.Period))
            .WithMessage(ValidationMessages.PeriodExceedMaxLength);
    }

    #endregion Constructors
}
