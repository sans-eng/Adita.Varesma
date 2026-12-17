using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Assets.Commands;

public sealed class CreateAssetCommandValidator : AbstractValidator<CreateAssetCommand>
{
    #region Constructors

    public CreateAssetCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage(ValidationMessages.AssetCodeIsRequired)
            .MaximumLength(50).WithMessage(ValidationMessages.AssetCodeExceedMaxLength);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.AssetNameIsRequired)
            .MaximumLength(150).WithMessage(ValidationMessages.AssetNameExceedMaxLength);

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage(ValidationMessages.InvalidAssetCategory);

        RuleFor(x => x.TotalQuantity)
            .GreaterThan(0).WithMessage(ValidationMessages.TotalQuantityMustBeGreaterThanZero);

        RuleFor(x => x.StorageLocation)
            .MaximumLength(200).WithMessage(ValidationMessages.StorageLocationExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.StorageLocation));

        RuleFor(x => x.PhotoPath)
            .MaximumLength(500).WithMessage(ValidationMessages.PhotoPathExceedMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.PhotoPath));
    }

    #endregion Constructors
}