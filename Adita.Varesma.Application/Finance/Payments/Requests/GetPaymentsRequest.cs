using Adita.Varesma.Application.Finance.Payments;
using Adita.Varesma.Application.Finance.Payments.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Payments.Requests;

public sealed record GetPaymentsRequest(
    PaymentQueryFilter Filter) : IRequest<GetPaymentsResponse>;