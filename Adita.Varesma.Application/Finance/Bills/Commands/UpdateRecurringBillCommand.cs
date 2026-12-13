using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed record UpdateRecurringBillCommand(
    Guid Id,
    string Title,
    decimal DefaultAmount,
    int DueDayOfMonth) : IRequest;