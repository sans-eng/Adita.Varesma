using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Bills.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Requests;

public sealed record ExistsForRecurringPeriodRequest(
    Guid HouseholdId,
    Guid RecurringBillId,
    int PeriodMonth,
    int PeriodYear) : IRequest<Outcome<ExistsForRecurringPeriodResponse>>;