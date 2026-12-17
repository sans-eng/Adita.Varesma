using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.CashAccounts.Requests;

public sealed class GetCashBookLedgerPagedRequestValidator : AbstractValidator<GetCashBookLedgerPagedRequest>
{
    #region Constructors

    public GetCashBookLedgerPagedRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new CashBookEntryQueryFilterValidator());
    }

    #endregion Constructors
}
