using Adita.Varesma.Domain.Common;

namespace Adita.Varesma.Domain.Inventory.Loans
{
    public sealed record AssetLoanApprovedEvent(
        Guid LoanId,
        string LoanNumber,
        Guid BorrowerResidentId,
        Guid ApprovedByUserId) : DomainEvent;
}
