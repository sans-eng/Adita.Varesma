using Adita.Varesma.Application.Abstractions.Pagination;
using FluentValidation;

namespace Adita.Varesma.Application.Common.Pagination;

public sealed class PaginatedFilterValidator<TFilter> : AbstractValidator<TFilter>
    where TFilter : IPaginatedFilter
{
    #region Constructors

    public PaginatedFilterValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Nomor halaman minimal 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Jumlah data per halaman antara 1 sampai 100.");
    }

    #endregion Constructors
}