using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class CompleteAssetLoanReturnCommandValidator : AbstractValidator<CompleteAssetLoanReturnCommand>
{
    #region Constructors

    public CompleteAssetLoanReturnCommandValidator()
    {
        RuleFor(x => x.LoanId)
            .NotEmpty().WithMessage("ID peminjaman wajib diisi.");

        RuleFor(x => x.ReturnedItems)
            .NotEmpty().WithMessage("Data pengembalian aset wajib diisi.");

        RuleForEach(x => x.ReturnedItems).ChildRules(item =>
        {
            item.RuleFor(i => i.AssetId)
                .NotEmpty().WithMessage("ID aset wajib diisi.");

            item.RuleFor(i => i.GoodQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Jumlah kondisi baik tidak boleh negatif.");

            item.RuleFor(i => i.DamagedQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Jumlah kondisi rusak tidak boleh negatif.");

            item.RuleFor(i => i)
                .Must(i => i.GoodQuantity + i.DamagedQuantity > 0)
                .WithMessage("Total jumlah dikembalikan harus lebih dari 0.");

            item.RuleFor(i => i.ConditionNote)
                .MaximumLength(500).WithMessage("Catatan kondisi maksimal 500 karakter.")
                .When(i => !string.IsNullOrWhiteSpace(i.ConditionNote));
        });
    }

    #endregion Constructors
}