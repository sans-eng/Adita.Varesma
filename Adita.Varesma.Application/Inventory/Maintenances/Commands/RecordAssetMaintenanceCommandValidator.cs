using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Maintenances.Commands;

public sealed class RecordAssetMaintenanceCommandValidator : AbstractValidator<RecordAssetMaintenanceCommand>
{
    #region Constructors

    public RecordAssetMaintenanceCommandValidator()
    {
        RuleFor(x => x.AssetId)
            .NotEmpty().WithMessage("ID aset wajib diisi.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Jenis pemeliharaan tidak valid.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Jumlah unit aset harus lebih dari 0.");

        RuleFor(x => x.Cost)
            .GreaterThanOrEqualTo(0).WithMessage("Biaya pemeliharaan tidak boleh negatif.");

        RuleFor(x => x.CashAccountIdForCost)
            .NotEmpty().WithMessage("Akun kas wajib dipilih jika biaya pemeliharaan lebih dari 0.")
            .When(x => x.Cost > 0);

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Deskripsi pemeliharaan wajib diisi.")
            .MaximumLength(500).WithMessage("Deskripsi pemeliharaan maksimal 500 karakter.");
    }

    #endregion Constructors
}