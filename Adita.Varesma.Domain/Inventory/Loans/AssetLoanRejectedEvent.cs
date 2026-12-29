using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Inventory.Loans
{
    public sealed record AssetLoanRejectedEvent(
        Guid LoanId,
        string LoanNumber,
        Guid BorrowerResidentId,
        string Reason) : DomainEvent;
}
