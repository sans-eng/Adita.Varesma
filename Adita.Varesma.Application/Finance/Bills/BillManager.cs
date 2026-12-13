using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Abstractions.Households;
using Adita.Varesma.Domain.Finance.Bills;
using Adita.Varesma.Domain.Households;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Finance.Bills;

public sealed class BillManager
{
    #region Private Fields

    private readonly IRepository<Bill> _billRepository;
    private readonly IRepository<RecurringBill> _recurringBillRepository;
    private readonly IRepository<Household> _householdRepository;
    private readonly IBillQueryService _billQueryService;
    private readonly IHouseholdQueryService _householdQueryService;
    private readonly IUnitOfWork _unitOfWork;

    #endregion Private Fields

    #region Constructors

    public BillManager(
        IRepository<Bill> billRepository,
        IRepository<RecurringBill> recurringBillRepository,
        IRepository<Household> householdRepository,
        IBillQueryService billQueryService,
        IHouseholdQueryService householdQueryService,
        IUnitOfWork unitOfWork)
    {
        _billRepository = billRepository;
        _recurringBillRepository = recurringBillRepository;
        _householdRepository = householdRepository;
        _billQueryService = billQueryService;
        _householdQueryService = householdQueryService;
        _unitOfWork = unitOfWork;
    }

    #endregion Constructors

    #region Public Methods

    public async Task<Guid> CreateSingleAsync(
        Guid householdId,
        string title,
        int periodMonth,
        int periodYear,
        decimal amount,
        DateOnly dueDate,
        CancellationToken cancellationToken = default)
    {
        _ = await _householdRepository.GetByIdAsync(householdId, cancellationToken)
            ?? throw new DomainException(DomainMessages.HouseholdNotFound, DomainExceptionCodes.HouseholdNotFound);

        var sequence = await _billQueryService.CountBillsInMonthAsync(periodMonth, periodYear, cancellationToken) + 1;
        var billNumber = $"INV/{periodYear}{periodMonth:D2}/{sequence:D4}";

        var bill = new Bill(householdId, billNumber, title, periodMonth, periodYear, amount, dueDate);

        _billRepository.Add(bill);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return bill.Id;
    }

    public async Task<int> GenerateMonthlyFromRecurringAsync(
        Guid recurringBillId,
        int periodMonth,
        int periodYear,
        CancellationToken cancellationToken = default)
    {
        var template = await _recurringBillRepository.GetByIdAsync(recurringBillId, cancellationToken)
            ?? throw new DomainException(DomainMessages.RecurringBillNotFound, DomainExceptionCodes.RecurringBillNotFound);

        if (!template.IsActive)
            throw new DomainException(DomainMessages.RecurringBillInactive, DomainExceptionCodes.RecurringBillInactive);

        if (periodMonth is < 1 or > 12)
            throw new DomainException(DomainMessages.BillInvalidPeriodMonth, DomainExceptionCodes.BillInvalidPeriodMonth);

        var activeHouseholdIds = await _householdQueryService.GetActiveHouseholdIdsAsync(cancellationToken);
        var currentSequence = await _billQueryService.CountBillsInMonthAsync(periodMonth, periodYear, cancellationToken);
        var dueDate = new DateOnly(periodYear, periodMonth, template.DueDayOfMonth);
        var createdCount = 0;

        foreach (var householdId in activeHouseholdIds)
        {
            if (await _billQueryService.ExistsForRecurringPeriodAsync(householdId, recurringBillId, periodMonth, periodYear, cancellationToken))
                continue;

            currentSequence++;
            var billNumber = $"INV/{periodYear}{periodMonth:D2}/{currentSequence:D4}";
            var billTitle = $"{template.Title} ({periodMonth:D2}/{periodYear})";

            _billRepository.Add(new Bill(
                householdId,
                billNumber,
                billTitle,
                periodMonth,
                periodYear,
                template.DefaultAmount,
                dueDate,
                recurringBillId));

            createdCount++;
        }

        if (createdCount > 0)
            await _unitOfWork.SaveChangesAsync(cancellationToken);

        return createdCount;
    }

    public async Task CancelAsync(Guid billId, CancellationToken cancellationToken = default)
    {
        var bill = await _billRepository.GetByIdAsync(billId, cancellationToken)
            ?? throw new DomainException(DomainMessages.BillNotFound, DomainExceptionCodes.BillNotFound);

        bill.Cancel();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}