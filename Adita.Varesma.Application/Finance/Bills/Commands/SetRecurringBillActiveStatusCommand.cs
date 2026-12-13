using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed record SetRecurringBillActiveStatusCommand(
    Guid Id,
    bool IsActive) : IRequest;