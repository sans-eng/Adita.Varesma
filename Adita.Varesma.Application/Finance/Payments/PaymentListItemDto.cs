using Adita.Varesma.Domain.Finance.Payments;

namespace Adita.Varesma.Application.Finance.Payments;

public sealed record PaymentListItemDto(
    Guid Id,
    Guid BillId,
    string BillNumber,
    string BillTitle,
    string HouseNumber,
    string CashAccountName,
    decimal Amount,
    PaymentMethod Method,
    PaymentStatus Status,
    string? ProofImagePath,
    string? RejectionReason,
    DateTime PaidAtUtc);