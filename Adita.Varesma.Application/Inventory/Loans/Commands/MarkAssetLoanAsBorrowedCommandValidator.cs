using FluentValidation;

namespace Adita.Varesma.Application.Inventory.Loans.Commands;

public sealed class MarkAssetLoanAsBorrowedCommandValidator : AbstractValidator<MarkAssetLoanAsBorrowedCommand>
{
    #region Constructors

    public MarkAssetLoanAsBorrowedCommandValidator()
    {
        RuleFor(x => x.LoanId)
            .NotEmpty().WithMessage("ID peminjaman wajib diisi.");
    }

    #endregion Constructors
}