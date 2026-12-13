using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class UpdateRecurringBillCommandHandler(
    RecurringBillManager recurringBillManager)
    : IRequestHandler<UpdateRecurringBillCommand>
{
    #region Private Fields

    private readonly RecurringBillManager _recurringBillManager = recurringBillManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        UpdateRecurringBillCommand request,
        CancellationToken cancellationToken)
    {
        await _recurringBillManager.UpdateAsync(
            request.Id,
            request.Title,
            request.DefaultAmount,
            request.DueDayOfMonth,
            cancellationToken);
    }

    #endregion Public Methods
}