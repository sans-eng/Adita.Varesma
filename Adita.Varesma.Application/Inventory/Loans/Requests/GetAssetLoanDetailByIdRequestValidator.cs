using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Loans.Requests;

public sealed class GetAssetLoanDetailByIdRequestValidator : AbstractValidator<GetAssetLoanDetailByIdRequest>
{
    #region Constructors

    public GetAssetLoanDetailByIdRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdIsRequired);
    }

    #endregion Constructors
}
