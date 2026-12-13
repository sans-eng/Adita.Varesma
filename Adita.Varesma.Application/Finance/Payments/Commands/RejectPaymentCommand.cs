using MediatR;

namespace Adita.Varesma.Application.Finance.Payments.Commands;

public sealed record RejectPaymentCommand(
    Guid PaymentId,
    string Reason) : IRequest;