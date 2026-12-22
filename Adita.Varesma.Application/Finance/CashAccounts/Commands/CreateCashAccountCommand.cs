using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.CashAccounts.Responses;
using Adita.Varesma.Domain.Finance.CashAccounts;
using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed record CreateCashAccountCommand(
    string Name,
    decimal InitialBalance = 0,
    string? AccountNumber = null) : IRequest<Outcome<CreateCashAccountResponse, CashError>>;