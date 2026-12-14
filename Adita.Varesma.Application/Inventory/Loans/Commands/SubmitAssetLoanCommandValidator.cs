using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class SubmitAssetLoanCommandValidator : AbstractValidator<SubmitAssetLoanCommand>
{
    #region Constructors

    public SubmitAssetLoanCommandValidator()
    {
        RuleFor(x => x.BorrowerResidentId)
            .NotEmpty().WithMessage("ID peminjam wajib diisi.");

        RuleFor(x => x.Purpose)
            .NotEmpty().WithMessage("Tujuan peminjaman wajib diisi.")
            .MaximumLength(500).WithMessage("Tujuan peminjaman maksimal 500 karakter.");

        RuleFor(x => x.ExpectedReturnDate)
            .GreaterThanOrEqualTo(x => x.BorrowDate)
            .WithMessage("Tanggal pengembalian tidak boleh sebelum tanggal pinjam.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Minimal harus ada 1 aset yang dipinjam.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.AssetId)
                .NotEmpty().WithMessage("ID aset wajib diisi.");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0).WithMessage("Jumlah pinjam harus lebih dari 0.");
        });
    }

    #endregion Constructors
}