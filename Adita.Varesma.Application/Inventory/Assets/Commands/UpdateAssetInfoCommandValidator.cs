using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Assets.Commands;

public sealed class UpdateAssetInfoCommandValidator : AbstractValidator<UpdateAssetInfoCommand>
{
    #region Constructors

    public UpdateAssetInfoCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID aset wajib diisi.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nama aset wajib diisi.")
            .MaximumLength(150).WithMessage("Nama aset maksimal 150 karakter.");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Kategori aset tidak valid.");

        RuleFor(x => x.StorageLocation)
            .MaximumLength(200).WithMessage("Lokasi penyimpanan maksimal 200 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.StorageLocation));

        RuleFor(x => x.PhotoPath)
            .MaximumLength(500).WithMessage("Path foto maksimal 500 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.PhotoPath));
    }

    #endregion Constructors
}