using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Maintenances.Requests;

public sealed class GetAssetMaintenancesRequestValidator : AbstractValidator<GetAssetMaintenancesRequest>
{
    #region Constructors

    public GetAssetMaintenancesRequestValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull().WithMessage(ValidationMessages.FilterIsRequired)
            .SetValidator(new AssetMaintenanceQueryFilterValidator());
    }

    #endregion Constructors
}
