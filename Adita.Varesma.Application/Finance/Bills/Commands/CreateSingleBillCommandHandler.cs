using Adita.Varesma.Application.Finance.Bills.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class CreateSingleBillCommandHandler(
    BillManager billManager)
    : IRequestHandler<CreateSingleBillCommand, CreateSingleBillResponse>
{
    #region Private Fields

    private readonly BillManager _billManager = billManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<CreateSingleBillResponse> Handle(
        CreateSingleBillCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _billManager.CreateSingleAsync(
            request.HouseholdId,
            request.Title,
            request.PeriodMonth,
            request.PeriodYear,
            request.Amount,
            request.DueDate,
            cancellationToken);

        return new CreateSingleBillResponse(id);
    }

    #endregion Public Methods
}