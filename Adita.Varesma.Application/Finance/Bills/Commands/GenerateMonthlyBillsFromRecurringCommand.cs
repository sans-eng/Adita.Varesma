using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Bills.Responses;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed record GenerateMonthlyBillsFromRecurringCommand(
    Guid RecurringBillId,
    int PeriodMonth,
    int PeriodYear) : IRequest<Outcome<GenerateMonthlyBillsFromRecurringResponse, BillError>>;