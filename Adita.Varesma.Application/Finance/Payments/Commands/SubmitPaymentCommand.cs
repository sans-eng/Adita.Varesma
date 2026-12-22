using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Payments.Responses;
using Adita.Varesma.Domain.Finance.Payments;
using MediatR;

namespace Adita.Varesma.Application.Finance.Payments.Commands;

public sealed record SubmitPaymentCommand(
    Guid BillId,
    Guid CashAccountId,
    decimal Amount,
    PaymentMethod Method,
    string? ProofImagePath = null) : IRequest<Outcome<SubmitPaymentResponse, PaymentError>>;