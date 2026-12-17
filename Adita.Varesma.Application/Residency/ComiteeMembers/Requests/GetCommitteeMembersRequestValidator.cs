using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Requests;

public sealed class GetCommitteeMembersRequestValidator : AbstractValidator<GetCommitteeMembersRequest>
{
    #region Constructors

    public GetCommitteeMembersRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new CommitteeMemberQueryFilterValidator());
    }

    #endregion Constructors
}
