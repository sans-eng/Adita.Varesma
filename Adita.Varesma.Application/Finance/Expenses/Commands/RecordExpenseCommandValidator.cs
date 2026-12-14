using FluentValidation;

namespace Adita.Varesma.Application.Finance.Expenses.Commands;

public sealed class RecordExpenseCommandValidator : AbstractValidator<RecordExpenseCommand>
{
    #region Constructors

    public RecordExpenseCommandValidator()
    {
        RuleFor(x => x.CashAccountId)
            .NotEmpty().WithMessage("ID akun kas wajib diisi.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Kategori pengeluaran wajib diisi.")
            .MaximumLength(100).WithMessage("Kategori pengeluaran maksimal 100 karakter.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Judul/keterangan pengeluaran wajib diisi.")
            .MaximumLength(150).WithMessage("Judul pengeluaran maksimal 150 karakter.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Nominal pengeluaran harus lebih dari 0.");

        RuleFor(x => x.ExpenseDate)
            .NotEmpty().WithMessage("Tanggal pengeluaran wajib diisi.");

        RuleFor(x => x.ReceiptImagePath)
            .MaximumLength(500).WithMessage("Path bukti pengeluaran maksimal 500 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.ReceiptImagePath));
    }

    #endregion Constructors
}