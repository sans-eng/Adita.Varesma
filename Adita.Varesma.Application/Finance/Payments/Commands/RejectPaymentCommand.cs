using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Payments;
using MediatR;

namespace Adita.Varesma.Application.Finance.Payments.Commands;

public sealed record RejectPaymentCommand(
    Guid PaymentId,
    string Reason) : IRequest<Outcome<Unit, PaymentError>>;