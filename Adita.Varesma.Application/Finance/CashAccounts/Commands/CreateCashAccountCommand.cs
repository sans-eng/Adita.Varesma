using Adita.Varesma.Application.Finance.CashAccounts.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed record CreateCashAccountCommand(
    string Name,
    decimal InitialBalance = 0,
    string? AccountNumber = null) : IRequest<CreateCashAccountResponse>;