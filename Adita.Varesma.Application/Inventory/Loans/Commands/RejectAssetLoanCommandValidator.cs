using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class RejectAssetLoanCommandValidator : AbstractValidator<RejectAssetLoanCommand>
{
    #region Constructors

    public RejectAssetLoanCommandValidator()
    {
        RuleFor(x => x.LoanId)
            .NotEmpty().WithMessage("ID peminjaman wajib diisi.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Alasan penolakan wajib diisi.")
            .MaximumLength(500).WithMessage("Alasan penolakan maksimal 500 karakter.");
    }

    #endregion Constructors
}