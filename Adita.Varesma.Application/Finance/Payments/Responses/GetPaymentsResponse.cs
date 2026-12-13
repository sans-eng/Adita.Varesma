using Adita.Varesma.Application.Abstractions;

namespace Adita.Varesma.Application.Finance.Payments.Responses;

public sealed record GetPaymentsResponse(
    PagedResult<PaymentListItemDto> Result);