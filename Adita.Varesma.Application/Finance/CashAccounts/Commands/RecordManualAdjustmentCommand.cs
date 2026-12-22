using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.CashAccounts;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed record RecordManualAdjustmentCommand(
    Guid CashAccountId,
    TransactionType Type,
    decimal Amount,
    string Description,
    string? ReferenceCode = null) : IRequest<Outcome<Unit, CashError>>;