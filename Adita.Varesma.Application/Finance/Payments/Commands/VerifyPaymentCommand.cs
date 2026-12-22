using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Payments;
using MediatR;

namespace Adita.Varesma.Application.Finance.Payments.Commands;

public sealed record VerifyPaymentCommand(Guid PaymentId) : IRequest<Outcome<Unit, PaymentError>>;