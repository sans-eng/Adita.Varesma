using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed record CompleteAssetLoanReturnCommand(
    Guid LoanId,
    IReadOnlyList<AssetLoanReturnInput> ReturnedItems) : IRequest<Outcome<Unit, AssetLoanError>>;