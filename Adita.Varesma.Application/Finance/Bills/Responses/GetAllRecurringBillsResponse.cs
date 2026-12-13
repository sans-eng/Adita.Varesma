using Adita.Varesma.Application.Finance.Bills;

namespace Adita.Varesma.Application.Finance.Bills.Responses;

public sealed record GetAllRecurringBillsResponse(
    IReadOnlyList<RecurringBillDto> RecurringBills);