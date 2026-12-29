using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Inventory.Loans
{
    public sealed record AssetLoanReturnedEvent(
        Guid LoanId,
        string LoanNumber,
        Guid BorrowerResidentId,
        int DamagedQuantity) : DomainEvent;
}
