using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Payments.Requests;

public sealed class HasPendingPaymentForBillRequestValidator : AbstractValidator<HasPendingPaymentForBillRequest>
{
    #region Constructors

    public HasPendingPaymentForBillRequestValidator()
    {
        RuleFor(x => x.BillId)
            .NotEmpty().WithMessage(ValidationMessages.BillIdIsRequired);
    }

    #endregion Constructors
}
