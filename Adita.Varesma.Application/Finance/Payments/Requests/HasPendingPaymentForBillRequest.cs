using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Payments.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Payments.Requests;

public sealed record HasPendingPaymentForBillRequest(
    Guid BillId) : IRequest<Outcome<HasPendingPaymentForBillResponse>>;