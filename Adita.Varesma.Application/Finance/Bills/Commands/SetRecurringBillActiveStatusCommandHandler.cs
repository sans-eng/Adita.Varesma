using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Bills;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class SetRecurringBillActiveStatusCommandHandler(
    IRecurringBillManager recurringBillManager)
    : IRequestHandler<SetRecurringBillActiveStatusCommand, Outcome<Unit, RecurringBillError>>
{
    #region Private Fields

    private readonly IRecurringBillManager _recurringBillManager = recurringBillManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, RecurringBillError>> Handle(
        SetRecurringBillActiveStatusCommand request,
        CancellationToken cancellationToken)
    {
        return await _recurringBillManager.SetActiveStatusAsync(
            request.Id,
            request.IsActive,
            cancellationToken);
    }

    #endregion Public Methods
}