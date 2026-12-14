using FluentValidation;

namespace Adita.Varesma.Application.Finance.CashAccounts.Commands;

public sealed class CreateCashAccountCommandValidator : AbstractValidator<CreateCashAccountCommand>
{
    #region Constructors

    public CreateCashAccountCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nama akun kas wajib diisi.")
            .MaximumLength(100).WithMessage("Nama akun kas maksimal 100 karakter.");

        RuleFor(x => x.InitialBalance)
            .GreaterThanOrEqualTo(0).WithMessage("Saldo awal tidak boleh negatif.");

        RuleFor(x => x.AccountNumber)
            .MaximumLength(50).WithMessage("Nomor rekening maksimal 50 karakter.")
            .When(x => !string.IsNullOrWhiteSpace(x.AccountNumber));
    }

    #endregion Constructors
}