using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed record CancelAssetLoanCommand(Guid LoanId) : IRequest;