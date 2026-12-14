using FluentValidation;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class CancelBillCommandValidator : AbstractValidator<CancelBillCommand>
{
    #region Constructors

    public CancelBillCommandValidator()
    {
        RuleFor(x => x.BillId)
            .NotEmpty().WithMessage("ID tagihan wajib diisi.");
    }

    #endregion Constructors
}