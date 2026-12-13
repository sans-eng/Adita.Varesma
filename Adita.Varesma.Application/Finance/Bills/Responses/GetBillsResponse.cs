using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Finance.Bills;

namespace Adita.Varesma.Application.Finance.Bills.Responses;

public sealed record GetBillsResponse(
    PagedResult<BillListItemDto> Result);