using FluentValidation;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class RecordManualAdjustmentCommandValidator : AbstractValidator<RecordManualAdjustmentCommand>
{
    #region Constructors

    public RecordManualAdjustmentCommandValidator()
    {
        RuleFor(x => x.CashAccountId)
            .NotEmpty().WithMessage("ID akun kas wajib diisi.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Jenis transaksi tidak valid.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Nominal penyesuaian harus lebih dari 0.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Keterangan penyesuaian wajib diisi.")
            .MaximumLength(500).WithMessage("Keterangan penyesuaian maksimal 500 karakter.");

        RuleFor(x => x.ReferenceCode)
            .MaximumLength(50).WithMessage("Kode referensi maksimal 50 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.ReferenceCode));
    }

    #endregion Constructors
}