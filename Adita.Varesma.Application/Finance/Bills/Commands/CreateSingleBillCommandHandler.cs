using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Finance.Bills.Responses;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class CreateSingleBillCommandHandler(
    IBillManager billManager)
    : IRequestHandler<CreateSingleBillCommand, Outcome<CreateSingleBillResponse, BillError>>
{
    #region Private Fields

    private readonly IBillManager _billManager = billManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<CreateSingleBillResponse, BillError>> Handle(
        CreateSingleBillCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _billManager.CreateSingleAsync(
            request.HouseholdId,
            request.Title,
            request.PeriodMonth,
            request.PeriodYear,
            request.Amount,
            request.DueDate,
            cancellationToken);

        return result.Map(id => new CreateSingleBillResponse(id));
    }

    #endregion Public Methods
}