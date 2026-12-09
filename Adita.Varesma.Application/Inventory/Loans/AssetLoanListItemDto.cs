using Adita.Varesma.Domain.Inventory.Loans;

namespace Adita.Varesma.Application.Inventory.Loans
{
    public sealed record AssetLoanListItemDto(
     Guid Id,
     string LoanNumber,
     string BorrowerName,
     string HouseNumber,
     string Purpose,
     DateOnly BorrowDate,
     DateOnly ExpectedReturnDate,
     LoanStatus Status,
     int TotalItemTypes);
}
