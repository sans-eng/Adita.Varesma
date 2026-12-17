using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class CancelBillCommandValidator : AbstractValidator<CancelBillCommand>
{
    #region Constructors

    public CancelBillCommandValidator()
    {
        RuleFor(x => x.BillId)
            .NotEmpty().WithMessage(ValidationMessages.BillIdIsRequired);
    }

    #endregion Constructors
}