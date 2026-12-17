using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Residency.Households.Requests;

public sealed class GetHouseholdDetailByIdRequestValidator : AbstractValidator<GetHouseholdDetailByIdRequest>
{
    #region Constructors

    public GetHouseholdDetailByIdRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdIsRequired);
    }

    #endregion Constructors
}
