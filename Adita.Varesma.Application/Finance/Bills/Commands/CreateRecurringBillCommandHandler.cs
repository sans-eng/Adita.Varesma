using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Finance.Bills.Responses;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed class CreateRecurringBillCommandHandler(
    IRecurringBillManager recurringBillManager)
    : IRequestHandler<CreateRecurringBillCommand, Outcome<CreateRecurringBillResponse, RecurringBillError>>
{
    #region Private Fields

    private readonly IRecurringBillManager _recurringBillManager = recurringBillManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<CreateRecurringBillResponse, RecurringBillError>> Handle(
        CreateRecurringBillCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _recurringBillManager.CreateAsync(
            request.Title,
            request.DefaultAmount,
            request.DueDayOfMonth,
            cancellationToken);

        return result.Map(id => new CreateRecurringBillResponse(id));
    }

    #endregion Public Methods
}