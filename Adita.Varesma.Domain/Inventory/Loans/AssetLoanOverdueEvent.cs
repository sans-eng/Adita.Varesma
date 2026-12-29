using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Inventory.Loans
{
    public sealed record AssetLoanOverdueEvent(
        Guid LoanId,
        string LoanNumber,
        Guid BorrowerResidentId,
        DateOnly ExpectedReturnDate) : DomainEvent;
}
