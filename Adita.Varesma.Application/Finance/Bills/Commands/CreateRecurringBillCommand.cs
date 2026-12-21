using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Bills.Responses;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed record CreateRecurringBillCommand(
    string Title,
    decimal DefaultAmount,
    int DueDayOfMonth) : IRequest<Outcome<CreateRecurringBillResponse, RecurringBillError>>;