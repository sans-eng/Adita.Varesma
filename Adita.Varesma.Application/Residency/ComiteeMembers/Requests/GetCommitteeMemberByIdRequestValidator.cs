using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Requests;

public sealed class GetCommitteeMemberByIdRequestValidator : AbstractValidator<GetCommitteeMemberByIdRequest>
{
    #region Constructors

    public GetCommitteeMemberByIdRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdIsRequired);
    }

    #endregion Constructors
}
