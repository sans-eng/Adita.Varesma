using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed record SetRecurringBillActiveStatusCommand(
    Guid Id,
    bool IsActive) : IRequest<Outcome<Unit, RecurringBillError>>;