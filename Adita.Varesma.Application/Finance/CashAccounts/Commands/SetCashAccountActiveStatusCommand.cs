using MediatR;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed record SetCashAccountActiveStatusCommand(
    Guid Id,
    bool IsActive) : IRequest;