using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Loans.Requests;

public sealed class GetAssetLoansRequestValidator : AbstractValidator<GetAssetLoansRequest>
{
    #region Constructors

    public GetAssetLoansRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new AssetLoanQueryFilterValidator());
    }

    #endregion Constructors
}
