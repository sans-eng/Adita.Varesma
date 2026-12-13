using Adita.Varesma.Application.Finance.Bills;
using Adita.Varesma.Application.Finance.Bills.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class CreateRecurringBillCommandHandler(
    RecurringBillManager recurringBillManager)
    : IRequestHandler<CreateRecurringBillCommand, CreateRecurringBillResponse>
{
    #region Private Fields

    private readonly RecurringBillManager _recurringBillManager = recurringBillManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<CreateRecurringBillResponse> Handle(
        CreateRecurringBillCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _recurringBillManager.CreateAsync(
            request.Title,
            request.DefaultAmount,
            request.DueDayOfMonth,
            cancellationToken);

        return new CreateRecurringBillResponse(id);
    }

    #endregion Public Methods
}