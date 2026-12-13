using Adita.Varesma.Application.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed record CompleteAssetLoanReturnCommand(
    Guid LoanId,
    IReadOnlyList<AssetLoanReturnInput> ReturnedItems) : IRequest;