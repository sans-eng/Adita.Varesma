using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Inventory.Loans
{
    public sealed record AssetLoanCanceledEvent(
        Guid LoanId,
        string LoanNumber,
        Guid BorrowerResidentId) : DomainEvent;
}
