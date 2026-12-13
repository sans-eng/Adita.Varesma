using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed record UpdateCashAccountInfoCommand(
    Guid Id,
    string Name,
    string? AccountNumber) : IRequest;