using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Assets.Commands;

public sealed class UpdateAssetInfoCommandValidator : AbstractValidator<UpdateAssetInfoCommand>
{
    #region Constructors

    public UpdateAssetInfoCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.AssetIdIsRequired);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.AssetNameIsRequired)
            .MaximumLength(150).WithMessage(ValidationMessages.AssetNameExceedMaxLength);

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage(ValidationMessages.InvalidAssetCategory);

        RuleFor(x => x.StorageLocation)
            .MaximumLength(200).WithMessage(ValidationMessages.StorageLocationExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.StorageLocation));

        RuleFor(x => x.PhotoPath)
            .MaximumLength(500).WithMessage(ValidationMessages.PhotoPathExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.PhotoPath));
    }

    #endregion Constructors
}