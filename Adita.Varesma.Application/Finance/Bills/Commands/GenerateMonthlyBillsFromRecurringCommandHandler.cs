using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Finance.Bills.Responses;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class GenerateMonthlyBillsFromRecurringCommandHandler(
    IBillManager billManager)
    : IRequestHandler<GenerateMonthlyBillsFromRecurringCommand, Outcome<GenerateMonthlyBillsFromRecurringResponse, BillError>>
{
    #region Private Fields

    private readonly IBillManager _billManager = billManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GenerateMonthlyBillsFromRecurringResponse, BillError>> Handle(
        GenerateMonthlyBillsFromRecurringCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _billManager.GenerateMonthlyFromRecurringAsync(
            request.RecurringBillId,
            request.PeriodMonth,
            request.PeriodYear,
            cancellationToken);

        return result.Map(createdCount => new GenerateMonthlyBillsFromRecurringResponse(createdCount));
    }

    #endregion Public Methods
}