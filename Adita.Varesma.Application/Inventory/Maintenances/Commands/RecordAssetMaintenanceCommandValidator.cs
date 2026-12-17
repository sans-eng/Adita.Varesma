using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Maintenances.Commands;

public sealed class RecordAssetMaintenanceCommandValidator : AbstractValidator<RecordAssetMaintenanceCommand>
{
    #region Constructors

    public RecordAssetMaintenanceCommandValidator()
    {
        RuleFor(x => x.AssetId)
            .NotEmpty().WithMessage(ValidationMessages.AssetIdIsRequired);

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage(ValidationMessages.InvalidMaintenanceType);

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage(ValidationMessages.MaintenanceQuantityMustBeGreaterThanZero);

        RuleFor(x => x.Cost)
            .GreaterThanOrEqualTo(0).WithMessage(ValidationMessages.MaintenanceCostMustNotBeNegative);

        RuleFor(x => x.CashAccountIdForCost)
            .NotEmpty().WithMessage(ValidationMessages.CashAccountRequiredWhenMaintenanceCostIsPositive)
            .When(x => x.Cost > 0);

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage(ValidationMessages.MaintenanceDescriptionIsRequired)
            .MaximumLength(500).WithMessage(ValidationMessages.MaintenanceDescriptionExceedMaxLength);
    }

    #endregion Constructors
}