using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Inventory.Loans
{
    public sealed record AssetLoanSubmittedEvent(
        Guid LoanId,
        string LoanNumber,
        Guid BorrowerResidentId,
        DateOnly BorrowDate,
        DateOnly ExpectedReturnDate) : DomainEvent;
}
