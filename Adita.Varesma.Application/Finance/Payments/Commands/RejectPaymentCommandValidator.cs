using FluentValidation;

namespace Adita.Varesma.Application.Finance.Payments.Commands;

public sealed class RejectPaymentCommandValidator : AbstractValidator<RejectPaymentCommand>
{
    #region Constructors

    public RejectPaymentCommandValidator()
    {
        RuleFor(x => x.PaymentId)
            .NotEmpty().WithMessage("ID pembayaran wajib diisi.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Alasan penolakan wajib diisi.")
            .MaximumLength(500).WithMessage("Alasan penolakan maksimal 500 karakter.");
    }

    #endregion Constructors
}