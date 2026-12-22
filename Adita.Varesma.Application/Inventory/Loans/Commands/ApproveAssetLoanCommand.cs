using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Inventory.Loans;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed record ApproveAssetLoanCommand(Guid LoanId) : IRequest<Outcome<Unit, AssetLoanError>>;