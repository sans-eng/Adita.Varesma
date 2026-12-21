using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills;

public sealed class RecurringBillManager(IRepository<RecurringBill> recurringBillRepository, IUnitOfWork unitOfWork) : IRecurringBillManager
{
    #region Private Fields

    private readonly IRepository<RecurringBill> _recurringBillRepository = recurringBillRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, RecurringBillError>> CreateAsync(
        string title,
        decimal defaultAmount,
        int dueDayOfMonth,
        CancellationToken cancellationToken = default)
    {
        var recurringBill = new RecurringBill(title, defaultAmount, dueDayOfMonth);

        _recurringBillRepository.Add(recurringBill);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return recurringBill.Id;
    }

    public async Task<Outcome<Unit, RecurringBillError>> UpdateAsync(
        Guid id,
        string title,
        decimal defaultAmount,
        int dueDayOfMonth,
        CancellationToken cancellationToken = default)
    {
        var recurringBill = await _recurringBillRepository.GetByIdAsync(id, cancellationToken);
        if (recurringBill is null)
        {
            return new RecurringBillNotFoundError(id);
        }

        recurringBill.Update(title, defaultAmount, dueDayOfMonth);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, RecurringBillError>> SetActiveStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken = default)
    {
        var recurringBill = await _recurringBillRepository.GetByIdAsync(id, cancellationToken);
        if (recurringBill is null)
        {
            return new RecurringBillNotFoundError(id);
        }

        if (isActive)
            recurringBill.Activate();
        else
            recurringBill.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;

    }

    #endregion Public Methods
}