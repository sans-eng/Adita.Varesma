using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Abstractions.Residency.Households;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Finance.Bills;
using Adita.Varesma.Domain.Residency;
using Adita.Varesma.Domain.Resources;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills;

public sealed class BillManager(
    IRepository<Bill> billRepository,
    IRepository<RecurringBill> recurringBillRepository,
    IRepository<Household> householdRepository,
    IBillQueryService billQueryService,
    IHouseholdQueryService householdQueryService,
    IUnitOfWork unitOfWork) : IBillManager
{
    #region Private Fields

    private readonly IRepository<Bill> _billRepository = billRepository;
    private readonly IRepository<RecurringBill> _recurringBillRepository = recurringBillRepository;
    private readonly IRepository<Household> _householdRepository = householdRepository;
    private readonly IBillQueryService _billQueryService = billQueryService;
    private readonly IHouseholdQueryService _householdQueryService = householdQueryService;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, BillError>> CreateSingleAsync(
        Guid householdId,
        string title,
        int periodMonth,
        int periodYear,
        decimal amount,
        DateOnly dueDate,
        CancellationToken cancellationToken = default)
    {
        var household = await _householdRepository.GetByIdAsync(householdId, cancellationToken);
        if(household is null)
        {
            return new BillInvalidHouseholdError(householdId);
        }

        var sequence = await _billQueryService.CountBillsInMonthAsync(periodMonth, periodYear, cancellationToken) + 1;
        var billNumber = $"INV/{periodYear}{periodMonth:D2}/{sequence:D4}";

        var bill = new Bill(householdId, billNumber, title, periodMonth, periodYear, amount, dueDate);

        _billRepository.Add(bill);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return bill.Id;
    }

    public async Task<Outcome<int, BillError>> GenerateMonthlyFromRecurringAsync(
        Guid recurringBillId,
        int periodMonth,
        int periodYear,
        CancellationToken cancellationToken = default)
    {
        var template = await _recurringBillRepository.GetByIdAsync(recurringBillId, cancellationToken);
        if(template is null)
        {
            return new BillRecurringBillNotFoundError(recurringBillId);
        }

        if (!template.IsActive)
            return new BillRecurringBillInactive(template.DefaultAmount);

        if (periodMonth is < 1 or > 12)
            return new BillInvalidPeriodMonthError();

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

    public async Task<Outcome<Unit, BillError>> CancelAsync(Guid billId, CancellationToken cancellationToken = default)
    {
        var bill = await _billRepository.GetByIdAsync(billId, cancellationToken);
        if (bill is null)
        {
            return new BillNotFoundError(billId);
        }

        bill.Cancel();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    #endregion Public Methods
}