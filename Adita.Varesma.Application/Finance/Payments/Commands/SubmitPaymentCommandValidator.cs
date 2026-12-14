using FluentValidation;

namespace Adita.Varesma.Application.Finance.Payments.Commands;

public sealed class SubmitPaymentCommandValidator : AbstractValidator<SubmitPaymentCommand>
{
    #region Constructors

    public SubmitPaymentCommandValidator()
    {
        RuleFor(x => x.BillId)
            .NotEmpty().WithMessage("ID tagihan wajib diisi.");

        RuleFor(x => x.CashAccountId)
            .NotEmpty().WithMessage("ID akun kas wajib diisi.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Nominal pembayaran harus lebih dari 0.");

        RuleFor(x => x.Method)
            .IsInEnum().WithMessage("Metode pembayaran tidak valid.");

        RuleFor(x => x.ProofImagePath)
            .MaximumLength(500).WithMessage("Path bukti pembayaran maksimal 500 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.ProofImagePath));
    }

    #endregion Constructors
}