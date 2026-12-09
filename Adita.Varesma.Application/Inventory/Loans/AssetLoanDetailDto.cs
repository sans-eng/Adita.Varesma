using Adita.Varesma.Domain.Inventory.Loans;

namespace Adita.Varesma.Application.Inventory.Loans
{
    public sealed record AssetLoanDetailDto(
     Guid Id,
     string LoanNumber,
     Guid BorrowerResidentId,
     string BorrowerName,
     string HouseNumber,
     string Purpose,
     DateOnly BorrowDate,
     DateOnly ExpectedReturnDate,
     DateTime? ActualReturnedAtUtc,
     LoanStatus Status,
     string? RejectionReason,
     IReadOnlyList<AssetLoanItemDetailDto> Items);
}
