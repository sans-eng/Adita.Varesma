using Adita.Varesma.Application.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class CancelBillCommandHandler(
    BillManager billManager)
    : IRequestHandler<CancelBillCommand>
{
    #region Private Fields

    private readonly BillManager _billManager = billManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        CancelBillCommand request,
        CancellationToken cancellationToken)
    {
        await _billManager.CancelAsync(
            request.BillId,
            cancellationToken);
    }

    #endregion Public Methods
}