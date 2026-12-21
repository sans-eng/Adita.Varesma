using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class UpdateRecurringBillCommandHandler(
    IRecurringBillManager recurringBillManager)
    : IRequestHandler<UpdateRecurringBillCommand, Outcome<Unit, RecurringBillError>>
{
    #region Private Fields

    private readonly IRecurringBillManager _recurringBillManager = recurringBillManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, RecurringBillError>> Handle(
        UpdateRecurringBillCommand request,
        CancellationToken cancellationToken)
    {
        return await _recurringBillManager.UpdateAsync(
            request.Id,
            request.Title,
            request.DefaultAmount,
            request.DueDayOfMonth,
            cancellationToken);
    }

    #endregion Public Methods
}