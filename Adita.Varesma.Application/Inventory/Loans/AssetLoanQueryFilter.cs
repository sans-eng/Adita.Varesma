using Adita.Varesma.Application.Abstractions.Pagination;
using Adita.Varesma.Domain.Inventory.Loans;

namespace Adita.Varesma.Application.Inventory.Loans;

public sealed record AssetLoanQueryFilter(
    int Page = 1,
    int PageSize = 10,
    Guid? BorrowerResidentId = null,
    LoanStatus? Status = null,
    DateOnly? BorrowDateFrom = null,
    DateOnly? BorrowDateTo = null,
    DateOnly? ExpectedReturnDateFrom = null,
    DateOnly? ExpectedReturnDateTo = null,
    bool? IsOverdue = null,
    string? LoanNumber = null,
    string? Purpose = null,
    string? Search = null) : IPaginatedFilter;