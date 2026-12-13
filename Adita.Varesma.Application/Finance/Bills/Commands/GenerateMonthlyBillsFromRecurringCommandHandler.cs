using Adita.Varesma.Application.Finance.Bills;
using Adita.Varesma.Application.Finance.Bills.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class GenerateMonthlyBillsFromRecurringCommandHandler(
    BillManager billManager)
    : IRequestHandler<GenerateMonthlyBillsFromRecurringCommand, GenerateMonthlyBillsFromRecurringResponse>
{
    #region Private Fields

    private readonly BillManager _billManager = billManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<GenerateMonthlyBillsFromRecurringResponse> Handle(
        GenerateMonthlyBillsFromRecurringCommand request,
        CancellationToken cancellationToken)
    {
        var createdCount = await _billManager.GenerateMonthlyFromRecurringAsync(
            request.RecurringBillId,
            request.PeriodMonth,
            request.PeriodYear,
            cancellationToken);

        return new GenerateMonthlyBillsFromRecurringResponse(createdCount);
    }

    #endregion Public Methods
}