namespace Adita.Varesma.Application.Abstractions.Pagination;

public interface IPaginatedRequest<out TFilter> where TFilter : IPaginatedFilter
{
    TFilter Filter { get; }
}