namespace Adita.Varesma.Application.Finance.Payments.Responses;

public sealed record HasPendingPaymentForBillResponse(
    bool HasPendingPayment);