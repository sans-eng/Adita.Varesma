using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Bills.Requests;

public sealed class GetBillsRequestValidator : AbstractValidator<GetBillsRequest>
{
    #region Constructors

    public GetBillsRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new BillQueryFilterValidator());
    }

    #endregion Constructors
}
