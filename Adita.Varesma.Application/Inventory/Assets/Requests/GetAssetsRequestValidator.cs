using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Assets.Requests;

public sealed class GetAssetsRequestValidator : AbstractValidator<GetAssetsRequest>
{
    #region Constructors

    public GetAssetsRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new AssetQueryFilterValidator());
    }

    #endregion Constructors
}
