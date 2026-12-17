using Adita.Varesma.Application.Abstractions.Pagination;
using Adita.Varesma.Application.Resources;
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
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new PaginatedFilterValidator<TFilter>());
    }

    #endregion Constructors
}