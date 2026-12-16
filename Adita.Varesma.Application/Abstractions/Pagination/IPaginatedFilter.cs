namespace Adita.Varesma.Application.Abstractions.Pagination;

public interface IPaginatedFilter
{
    int Page { get; }
    int PageSize { get; }
}