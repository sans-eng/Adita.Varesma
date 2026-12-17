using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Assets.Requests;

public sealed class ExistsAssetByCodeRequestValidator : AbstractValidator<ExistsAssetByCodeRequest>
{
    #region Constructors

    public ExistsAssetByCodeRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage(ValidationMessages.AssetCodeIsRequired)
            .MaximumLength(50).WithMessage(ValidationMessages.AssetCodeExceedMaxLength);

        RuleFor(x => x.ExcludeId)
            .NotEqual(Guid.Empty)
            .When(x => x.ExcludeId.HasValue)
            .WithMessage(ValidationMessages.InvalidId);
    }

    #endregion Constructors
}
