using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Assets.Requests;

public sealed class GetAssetByIdRequestValidator : AbstractValidator<GetAssetByIdRequest>
{
    #region Constructors

    public GetAssetByIdRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(ValidationMessages.IdIsRequired);
    }

    #endregion Constructors
}
