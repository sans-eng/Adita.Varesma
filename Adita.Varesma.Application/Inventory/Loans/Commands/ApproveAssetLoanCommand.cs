using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed record ApproveAssetLoanCommand(Guid LoanId) : IRequest;