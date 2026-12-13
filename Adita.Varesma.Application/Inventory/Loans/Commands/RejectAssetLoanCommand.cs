using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed record RejectAssetLoanCommand(
    Guid LoanId,
    string Reason) : IRequest;