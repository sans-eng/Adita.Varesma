using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.CashAccounts;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed record UpdateCashAccountInfoCommand(
    Guid Id,
    string Name,
    string? AccountNumber) : IRequest<Outcome<Unit, CashError>>;