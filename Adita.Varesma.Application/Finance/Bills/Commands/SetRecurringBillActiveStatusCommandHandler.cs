using Adita.Varesma.Application.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class SetRecurringBillActiveStatusCommandHandler(
    RecurringBillManager recurringBillManager)
    : IRequestHandler<SetRecurringBillActiveStatusCommand>
{
    #region Private Fields

    private readonly RecurringBillManager _recurringBillManager = recurringBillManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        SetRecurringBillActiveStatusCommand request,
        CancellationToken cancellationToken)
    {
        await _recurringBillManager.SetActiveStatusAsync(
            request.Id,
            request.IsActive,
            cancellationToken);
    }

    #endregion Public Methods
}