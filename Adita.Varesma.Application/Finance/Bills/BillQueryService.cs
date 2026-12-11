using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Bills;
using Adita.Varesma.Domain.Households;

namespace Adita.Varesma.Application.Finance.Bills
{
    public class BillQueryService(IRepository<Bill> billRepository, IRepository<RecurringBill> recurringBillRepository, IRepository<Household> householdRepository, IRepository<Resident> residentRepository) : IBillQueryService
    {
        #region Private fields
        private readonly IRepository<Bill> _billRepository = billRepository;
        private readonly IRepository<RecurringBill> _recurringBillRepository = recurringBillRepository;
        private readonly IRepository<Household> _householdRepository = householdRepository;
        private readonly IRepository<Resident> _residentRepository = residentRepository;
        #endregion Private fields

        #region Public methods
        public async Task<int> CountBillsInMonthAsync(int periodMonth, int periodYear, CancellationToken cancellationToken = default)
        {
            return await _billRepository.CountAsync(x => x.PeriodMonth == periodMonth && x.PeriodYear == periodYear, cancellationToken);
        }
        public async Task<bool> ExistsForRecurringPeriodAsync(Guid householdId, Guid recurringBillId, int periodMonth, int periodYear, CancellationToken cancellationToken = default)
        {
            return await _billRepository.AnyAsync(
                    x => x.HouseholdId == householdId &&
                         x.RecurringBillId == recurringBillId &&
                         x.PeriodMonth == periodMonth &&
                         x.PeriodYear == periodYear,
                    cancellationToken);
        }
        public async Task<IReadOnlyList<RecurringBillDto>> GetAllRecurringBillsAsync(bool? isActive = default, CancellationToken cancellationToken = default)
        {
            var predicate = PredicateBuilder.True<RecurringBill>();

            if (isActive.HasValue)
            {
                predicate = predicate.And(x => x.IsActive == isActive.Value);
            }

            var result = await _recurringBillRepository.GetPagedAsync(
                page: 1,
                pageSize: int.MaxValue,
                selector: x => new RecurringBillDto(
                    x.Id,
                    x.Title,
                    x.DefaultAmount,
                    x.DueDayOfMonth,
                    x.IsActive),
                predicate: predicate,
                orderBy: q => q.OrderBy(x => x.Title),
                cancellationToken: cancellationToken);

            return result.Items;
        }
        public async Task<PagedResult<BillListItemDto>> GetPagedAsync(BillQueryFilter filter, CancellationToken cancellationToken = default)
        {
            var predicate = PredicateBuilder.True<Bill>();

            if (filter.HouseholdId.HasValue)
            {
                predicate = predicate.And(x => x.HouseholdId == filter.HouseholdId.Value);
            }

            if (filter.RecurringBillId.HasValue)
            {
                predicate = predicate.And(x => x.RecurringBillId == filter.RecurringBillId.Value);
            }

            if (filter.IsRecurring.HasValue)
            {
                predicate = filter.IsRecurring.Value
                    ? predicate.And(x => x.RecurringBillId != null)
                    : predicate.And(x => x.RecurringBillId == null);
            }

            if (!string.IsNullOrWhiteSpace(filter.BillNumber))
            {
                var billNumberTerm = filter.BillNumber.Trim();
                predicate = predicate.And(x => x.BillNumber.Contains(billNumberTerm));
            }

            if (!string.IsNullOrWhiteSpace(filter.Title))
            {
                var titleTerm = filter.Title.Trim();
                predicate = predicate.And(x => x.Title.Contains(titleTerm));
            }

            if (filter.PeriodMonth.HasValue)
            {
                predicate = predicate.And(x => x.PeriodMonth == filter.PeriodMonth.Value);
            }

            if (filter.PeriodYear.HasValue)
            {
                predicate = predicate.And(x => x.PeriodYear == filter.PeriodYear.Value);
            }

            if (filter.Status.HasValue)
            {
                predicate = predicate.And(x => x.Status == filter.Status.Value);
            }

            if (filter.DueDateFrom.HasValue)
            {
                predicate = predicate.And(x => x.DueDate >= filter.DueDateFrom.Value);
            }

            if (filter.DueDateTo.HasValue)
            {
                predicate = predicate.And(x => x.DueDate <= filter.DueDateTo.Value);
            }

            if (filter.MinAmount.HasValue)
            {
                predicate = predicate.And(x => x.Amount >= filter.MinAmount.Value);
            }

            if (filter.MaxAmount.HasValue)
            {
                predicate = predicate.And(x => x.Amount <= filter.MaxAmount.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var searchTerm = filter.Search.Trim();
                predicate = predicate.And(x =>
                    x.BillNumber.Contains(searchTerm) ||
                    x.Title.Contains(searchTerm));
            }

            var pagedBills = await _billRepository.GetPagedAsync(
                page: filter.Page,
                pageSize: filter.PageSize,
                selector: x => new
                {
                    x.Id,
                    x.BillNumber,
                    x.HouseholdId,
                    x.Title,
                    x.PeriodMonth,
                    x.PeriodYear,
                    x.Amount,
                    x.PaidAmount,
                    RemainingAmount = x.Amount - x.PaidAmount,
                    x.DueDate,
                    x.Status
                },
                predicate: predicate,
                orderBy: q => q
                    .OrderByDescending(x => x.PeriodYear)
                    .ThenByDescending(x => x.PeriodMonth)
                    .ThenByDescending(x => x.DueDate),
                cancellationToken: cancellationToken);

            var householdIds = pagedBills.Items
                .Select(x => x.HouseholdId)
                .Distinct()
                .ToList();

            var houseNumberMap = householdIds.Count == 0
                ? []
                : (await _householdRepository.GetPagedAsync(
                    page: 1,
                    pageSize: householdIds.Count,
                    selector: h => new { h.Id, h.HouseNumber },
                    predicate: h => householdIds.Contains(h.Id),
                    cancellationToken: cancellationToken)).Items
                    .ToDictionary(h => h.Id, h => h.HouseNumber);

            var headOfHouseholdMap = householdIds.Count == 0
                ? []
                : (await _residentRepository.GetPagedAsync(
                    page: 1,
                    pageSize: int.MaxValue,
                    selector: r => new
                    {
                        HouseholdId = r.HouseholdId!.Value,
                        r.FullName
                    },
                    predicate: r =>
                        r.HouseholdId.HasValue &&
                        householdIds.Contains(r.HouseholdId.Value) &&
                        r.Role == FamilyRole.Head &&
                        r.Status == ResidentStatus.Active,
                    cancellationToken: cancellationToken)).Items
                    .GroupBy(r => r.HouseholdId)
                    .ToDictionary(g => g.Key, g => g.First().FullName);

            var items = pagedBills.Items
                .Select(x => new BillListItemDto(
                    x.Id,
                    x.BillNumber,
                    x.HouseholdId,
                    houseNumberMap.GetValueOrDefault(x.HouseholdId, "-"),
                    headOfHouseholdMap.GetValueOrDefault(x.HouseholdId),
                    x.Title,
                    x.PeriodMonth,
                    x.PeriodYear,
                    x.Amount,
                    x.PaidAmount,
                    x.RemainingAmount,
                    x.DueDate,
                    x.Status))
                .ToList();

            return new PagedResult<BillListItemDto>(
                items,
                pagedBills.TotalCount,
                pagedBills.Page,
                pagedBills.PageSize);
        }
        #endregion Public methods
    }
}
