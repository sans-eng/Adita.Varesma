using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Bills
{
    public class BillQueryFilterValidator : AbstractValidator<BillQueryFilter>
    {
        #region Constructors
        public BillQueryFilterValidator()
        {
            Include(new PaginatedFilterValidator<BillQueryFilter>());

            RuleFor(x => x.BillNumber)
                .MaximumLength(50)
                .When(x => !string.IsNullOrWhiteSpace(x.BillNumber))
                .WithMessage(ValidationMessages.BillNumberFilterExceedMaxLength);

            RuleFor(x => x.Title)
                .MaximumLength(150)
                .When(x => !string.IsNullOrWhiteSpace(x.Title))
                .WithMessage(ValidationMessages.TitleFilterExceedMaxLength);

            RuleFor(x => x.Search)
                .MaximumLength(150)
                .When(x => !string.IsNullOrWhiteSpace(x.Search))
                .WithMessage(ValidationMessages.SearchKeywordExceedMaxLength);

            RuleFor(x => x.Status)
                .IsInEnum()
                .When(x => x.Status.HasValue)
                .WithMessage(ValidationMessages.InvalidBillStatus);

            RuleFor(x => x.PeriodMonth)
                .InclusiveBetween(1, 12)
                .When(x => x.PeriodMonth.HasValue)
                .WithMessage(ValidationMessages.InvalidBillPeriodMonth);

            RuleFor(x => x.PeriodYear)
                .InclusiveBetween(2000, 2100)
                .When(x => x.PeriodYear.HasValue)
                .WithMessage(ValidationMessages.InvalidPeriodYear);

            RuleFor(x => x.DueDateFrom)
                .LessThanOrEqualTo(x => x.DueDateTo!.Value)
                .When(x => x.DueDateFrom.HasValue && x.DueDateTo.HasValue)
                .WithMessage(ValidationMessages.InvalidDueDateRange);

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
}
