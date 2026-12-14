using FluentValidation;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class SetRecurringBillActiveStatusCommandValidator : AbstractValidator<SetRecurringBillActiveStatusCommand>
{
    #region Constructors

    public SetRecurringBillActiveStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID tagihan rutin wajib diisi.");
    }

    #endregion Constructors
}