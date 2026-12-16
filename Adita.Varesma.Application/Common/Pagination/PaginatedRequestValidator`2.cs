using Adita.Varesma.Application.Abstractions.Pagination;
using FluentValidation;

namespace Adita.Varesma.Application.Common.Pagination;

public abstract class PaginatedRequestValidator<TRequest, TFilter> : AbstractValidator<TRequest>
    where TRequest : IPaginatedRequest<TFilter>
    where TFilter : IPaginatedFilter
{
    #region Constructors

    protected PaginatedRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage("Filter pencarian wajib diisi.")
            .SetValidator(new PaginatedFilterValidator<TFilter>());
    }

    #endregion Constructors
}