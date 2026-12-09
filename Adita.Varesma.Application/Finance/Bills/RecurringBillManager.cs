using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Finance.Bills;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Finance.Bills;

public sealed class RecurringBillManager
{
    #region Private Fields

    private readonly IRepository<RecurringBill> _recurringBillRepository;
    private readonly IUnitOfWork _unitOfWork;

    #endregion Private Fields

    #region Constructors

    public RecurringBillManager(IRepository<RecurringBill> recurringBillRepository, IUnitOfWork unitOfWork)
    {
        _recurringBillRepository = recurringBillRepository;
        _unitOfWork = unitOfWork;
    }

    #endregion Constructors

    #region Public Methods

    public async Task<Guid> CreateAsync(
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

    public async Task UpdateAsync(
        Guid id,
        string title,
        decimal defaultAmount,
        int dueDayOfMonth,
        CancellationToken cancellationToken = default)
    {
        var recurringBill = await _recurringBillRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainMessages.RecurringBillNotFound, DomainExceptionCodes.RecurringBillNotFound);

        recurringBill.Update(title, defaultAmount, dueDayOfMonth);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task SetActiveStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken = default)
    {
        var recurringBill = await _recurringBillRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainMessages.RecurringBillNotFound, DomainExceptionCodes.RecurringBillNotFound);

        if (isActive)
            recurringBill.Activate();
        else
            recurringBill.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}