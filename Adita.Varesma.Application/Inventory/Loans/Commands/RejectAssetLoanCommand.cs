using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed record RejectAssetLoanCommand(
    Guid LoanId,
    string Reason) : IRequest<Outcome<Unit, AssetLoanError>>;