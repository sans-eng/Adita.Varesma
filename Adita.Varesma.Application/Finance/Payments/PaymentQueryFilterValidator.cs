using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Payments;

public sealed class PaymentQueryFilterValidator : AbstractValidator<PaymentQueryFilter>
{
    #region Constructors

    public PaymentQueryFilterValidator()
    {
        Include(new PaginatedFilterValidator<PaymentQueryFilter>());

        RuleFor(x => x.Method)
            .IsInEnum()
            .When(x => x.Method.HasValue)
            .WithMessage(ValidationMessages.InvalidPaymentMethod);

        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue)
            .WithMessage(ValidationMessages.InvalidPaymentStatus);

        RuleFor(x => x.PaidToUtc)
            .GreaterThanOrEqualTo(x => x.PaidFromUtc!.Value)
            .When(x => x.PaidFromUtc.HasValue && x.PaidToUtc.HasValue)
            .WithMessage(ValidationMessages.InvalidFilterDateRange);

        RuleFor(x => x.MinAmount)
            .GreaterThanOrEqualTo(0m)
            .When(x => x.MinAmount.HasValue)
            .WithMessage(ValidationMessages.AmountFilterMustBeGreaterThanOrEqualToZero);

        RuleFor(x => x.MaxAmount)
            .GreaterThanOrEqualTo(0m)
            .When(x => x.MaxAmount.HasValue)
            .WithMessage(ValidationMessages.AmountFilterMustBeGreaterThanOrEqualToZero);

        RuleFor(x => x.MinAmount)
            .LessThanOrEqualTo(x => x.MaxAmount!.Value)
            .When(x => x.MinAmount.HasValue && x.MaxAmount.HasValue)
            .WithMessage(ValidationMessages.InvalidAmountRange);
    }

    #endregion Constructors
}
