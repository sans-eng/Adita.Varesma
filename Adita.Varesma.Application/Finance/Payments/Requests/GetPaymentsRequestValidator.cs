using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Payments.Requests;

public sealed class GetPaymentsRequestValidator : AbstractValidator<GetPaymentsRequest>
{
    #region Constructors

    public GetPaymentsRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new PaymentQueryFilterValidator());
    }

    #endregion Constructors
}
