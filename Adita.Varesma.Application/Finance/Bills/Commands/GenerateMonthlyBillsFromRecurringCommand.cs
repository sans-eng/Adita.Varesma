using Adita.Varesma.Application.Finance.Bills.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed record GenerateMonthlyBillsFromRecurringCommand(
    Guid RecurringBillId,
    int PeriodMonth,
    int PeriodYear) : IRequest<GenerateMonthlyBillsFromRecurringResponse>;