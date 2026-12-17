using Adita.Varesma.Application.Abstractions.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Common.Pagination;

public sealed class PaginatedFilterValidator<TFilter> : AbstractValidator<TFilter>
    where TFilter : IPaginatedFilter
{
    #region Constructors

    public PaginatedFilterValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage(ValidationMessages.InvalidPageNumber);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage(ValidationMessages.InvalidPageSize);
    }

    #endregion Constructors
}