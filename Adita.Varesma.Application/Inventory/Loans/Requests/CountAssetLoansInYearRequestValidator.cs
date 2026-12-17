using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Loans.Requests;

public sealed class CountAssetLoansInYearRequestValidator : AbstractValidator<CountAssetLoansInYearRequest>
{
    #region Constructors

    public CountAssetLoansInYearRequestValidator()
    {
        RuleFor(x => x.Year)
            .InclusiveBetween(2000, 2100).WithMessage(ValidationMessages.InvalidYear);
    }

    #endregion Constructors
}
