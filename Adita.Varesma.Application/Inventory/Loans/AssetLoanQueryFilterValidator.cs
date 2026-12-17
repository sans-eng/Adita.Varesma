using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Loans;

public sealed class AssetLoanQueryFilterValidator : AbstractValidator<AssetLoanQueryFilter>
{
    #region Constructors

    public AssetLoanQueryFilterValidator()
    {
        Include(new PaginatedFilterValidator<AssetLoanQueryFilter>());

        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue)
            .WithMessage(ValidationMessages.InvalidLoanStatus);

        RuleFor(x => x.BorrowDateTo)
            .GreaterThanOrEqualTo(x => x.BorrowDateFrom!.Value)
            .When(x => x.BorrowDateFrom.HasValue && x.BorrowDateTo.HasValue)
            .WithMessage(ValidationMessages.InvalidFilterDateRange);

        RuleFor(x => x.ExpectedReturnDateTo)
            .GreaterThanOrEqualTo(x => x.ExpectedReturnDateFrom!.Value)
            .When(x => x.ExpectedReturnDateFrom.HasValue && x.ExpectedReturnDateTo.HasValue)
            .WithMessage(ValidationMessages.InvalidFilterDateRange);

        RuleFor(x => x.LoanNumber)
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.LoanNumber))
            .WithMessage(ValidationMessages.LoanNumberFilterExceedMaxLength);

        RuleFor(x => x.Purpose)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Purpose))
            .WithMessage(ValidationMessages.PurposeFilterExceedMaxLength);

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage(ValidationMessages.SearchKeywordExceedMaxLength);
    }

    #endregion Constructors
}
