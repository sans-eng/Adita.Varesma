using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Assets;

public sealed class AssetQueryFilterValidator : AbstractValidator<AssetQueryFilter>
{
    #region Constructors

    public AssetQueryFilterValidator()
    {
        Include(new PaginatedFilterValidator<AssetQueryFilter>());

        RuleFor(x => x.Category)
            .IsInEnum()
            .When(x => x.Category.HasValue)
            .WithMessage(ValidationMessages.InvalidAssetCategory);

        RuleFor(x => x.Code)
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.Code))
            .WithMessage(ValidationMessages.CodeFilterExceedMaxLength);

        RuleFor(x => x.Name)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Name))
            .WithMessage(ValidationMessages.NameFilterExceedMaxLength);

        RuleFor(x => x.StorageLocation)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.StorageLocation))
            .WithMessage(ValidationMessages.StorageLocationFilterExceedMaxLength);

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage(ValidationMessages.SearchKeywordExceedMaxLength);
    }

    #endregion Constructors
}
