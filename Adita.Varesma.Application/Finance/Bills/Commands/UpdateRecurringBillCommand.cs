using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed record UpdateRecurringBillCommand(
    Guid Id,
    string Title,
    decimal DefaultAmount,
    int DueDayOfMonth) : IRequest<Outcome<Unit, RecurringBillError>>;