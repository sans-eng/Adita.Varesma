using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed record MarkAssetLoanAsBorrowedCommand(Guid LoanId) : IRequest;