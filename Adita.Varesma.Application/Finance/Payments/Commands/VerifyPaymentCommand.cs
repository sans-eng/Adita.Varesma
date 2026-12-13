using MediatR;

namespace Adita.Varesma.Application.Finance.Payments.Commands;

public sealed record VerifyPaymentCommand(Guid PaymentId) : IRequest;