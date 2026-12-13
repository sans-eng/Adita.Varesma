using Adita.Varesma.Application.Finance.Bills.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed record CreateRecurringBillCommand(
    string Title,
    decimal DefaultAmount,
    int DueDayOfMonth) : IRequest<CreateRecurringBillResponse>;