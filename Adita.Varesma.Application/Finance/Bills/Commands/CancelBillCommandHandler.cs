using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class CancelBillCommandHandler(
    IBillManager billManager)
    : IRequestHandler<CancelBillCommand, Outcome<Unit, BillError>>
{
    #region Private Fields

    private readonly IBillManager _billManager = billManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, BillError>> Handle(
        CancelBillCommand request,
        CancellationToken cancellationToken)
    {
        return await _billManager.CancelAsync(
            request.BillId,
            cancellationToken);
    }

    #endregion Public Methods
}