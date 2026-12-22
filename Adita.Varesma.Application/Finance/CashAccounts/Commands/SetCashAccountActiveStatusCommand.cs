using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.CashAccounts;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed record SetCashAccountActiveStatusCommand(
    Guid Id,
    bool IsActive) : IRequest<Outcome<Unit, CashError>>;