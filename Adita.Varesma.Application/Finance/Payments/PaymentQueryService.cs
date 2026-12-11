using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Finance.Payments;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Bills;
using Adita.Varesma.Domain.Finance.CashAccounts;
using Adita.Varesma.Domain.Finance.Payments;
using Adita.Varesma.Domain.Households;

namespace Adita.Varesma.Application.Finance.Payments;

public class PaymentQueryService(
    IRepository<Payment> paymentRepository,
    IRepository<Bill> billRepository,
    IRepository<Household> householdRepository,
    IRepository<CashAccount> cashAccountRepository) : IPaymentQueryService
{
    #region Private fields

    private readonly IRepository<Payment> _paymentRepository = paymentRepository;
    private readonly IRepository<Bill> _billRepository = billRepository;
    private readonly IRepository<Household> _householdRepository = householdRepository;
    private readonly IRepository<CashAccount> _cashAccountRepository = cashAccountRepository;

    #endregion Private fields

    #region Public methods

    public async Task<PagedResult<PaymentListItemDto>> GetPagedAsync(
        PaymentQueryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<Payment>();

        if (filter.BillId.HasValue)
        {
            predicate = predicate.And(x => x.BillId == filter.BillId.Value);
        }

        if (filter.HouseholdId.HasValue)
        {
            var householdBills = await _billRepository.GetPagedAsync(
                page: 1,
                pageSize: int.MaxValue,
                selector: b => b.Id,
                predicate: b => b.HouseholdId == filter.HouseholdId.Value,
                cancellationToken: cancellationToken);

            var householdBillIds = householdBills.Items;
            if (householdBillIds.Count == 0)
            {
                return new PagedResult<PaymentListItemDto>([], 0, filter.Page, filter.PageSize);
            }

            predicate = predicate.And(x => householdBillIds.Contains(x.BillId));
        }

        if (filter.CashAccountId.HasValue)
        {
            predicate = predicate.And(x => x.CashAccountId == filter.CashAccountId.Value);
        }

        if (filter.Method.HasValue)
        {
            predicate = predicate.And(x => x.Method == filter.Method.Value);
        }

        if (filter.Status.HasValue)
        {
            predicate = predicate.And(x => x.Status == filter.Status.Value);
        }

        if (filter.PaidFromUtc.HasValue)
        {
            predicate = predicate.And(x => x.PaidAtUtc >= filter.PaidFromUtc.Value);
        }

        if (filter.PaidToUtc.HasValue)
        {
            predicate = predicate.And(x => x.PaidAtUtc <= filter.PaidToUtc.Value);
        }

        if (filter.MinAmount.HasValue)
        {
            predicate = predicate.And(x => x.Amount >= filter.MinAmount.Value);
        }

        if (filter.MaxAmount.HasValue)
        {
            predicate = predicate.And(x => x.Amount <= filter.MaxAmount.Value);
        }

        if (filter.HasProof.HasValue)
        {
            predicate = filter.HasProof.Value
                ? predicate.And(x => x.ProofImagePath != null)
                : predicate.And(x => x.ProofImagePath == null);
        }

        var pagedPayments = await _paymentRepository.GetPagedAsync(
            page: filter.Page,
            pageSize: filter.PageSize,
            selector: x => new
            {
                x.Id,
                x.BillId,
                x.CashAccountId,
                x.Amount,
                x.Method,
                x.Status,
                x.ProofImagePath,
                x.RejectionReason,
                x.PaidAtUtc
            },
            predicate: predicate,
            orderBy: q => q.OrderByDescending(x => x.PaidAtUtc),
            cancellationToken: cancellationToken);

        var billIds = pagedPayments.Items
            .Select(x => x.BillId)
            .Distinct()
            .ToList();

        var bills = billIds.Count == 0
            ? []
            : (await _billRepository.GetPagedAsync(
                page: 1,
                pageSize: billIds.Count,
                selector: b => new
                {
                    b.Id,
                    b.BillNumber,
                    b.Title,
                    b.HouseholdId
                },
                predicate: b => billIds.Contains(b.Id),
                cancellationToken: cancellationToken)).Items;

        var billMap = bills.ToDictionary(b => b.Id);

        var householdIds = bills
            .Select(b => b.HouseholdId)
            .Distinct()
            .ToList();

        var houseNumberMap = householdIds.Count == 0
            ? new Dictionary<Guid, string>()
            : (await _householdRepository.GetPagedAsync(
                page: 1,
                pageSize: householdIds.Count,
                selector: h => new { h.Id, h.HouseNumber },
                predicate: h => householdIds.Contains(h.Id),
                cancellationToken: cancellationToken)).Items
                .ToDictionary(h => h.Id, h => h.HouseNumber);

        var cashAccountIds = pagedPayments.Items
            .Select(x => x.CashAccountId)
            .Distinct()
            .ToList();

        var accountNameMap = cashAccountIds.Count == 0
            ? new Dictionary<Guid, string>()
            : (await _cashAccountRepository.GetPagedAsync(
                page: 1,
                pageSize: cashAccountIds.Count,
                selector: a => new { a.Id, a.Name },
                predicate: a => cashAccountIds.Contains(a.Id),
                cancellationToken: cancellationToken)).Items
                .ToDictionary(a => a.Id, a => a.Name);

        var items = pagedPayments.Items
            .Select(x =>
            {
                billMap.TryGetValue(x.BillId, out var bill);
                var houseNumber = bill is not null
                    ? houseNumberMap.GetValueOrDefault(bill.HouseholdId, "-")
                    : "-";

                return new PaymentListItemDto(
                    x.Id,
                    x.BillId,
                    bill?.BillNumber ?? "-",
                    bill?.Title ?? "-",
                    houseNumber,
                    accountNameMap.GetValueOrDefault(x.CashAccountId, "-"),
                    x.Amount,
                    x.Method,
                    x.Status,
                    x.ProofImagePath,
                    x.RejectionReason,
                    x.PaidAtUtc);
            })
            .ToList();

        return new PagedResult<PaymentListItemDto>(
            items,
            pagedPayments.TotalCount,
            pagedPayments.Page,
            pagedPayments.PageSize);
    }

    public async Task<bool> HasPendingPaymentForBillAsync(
        Guid billId,
        CancellationToken cancellationToken = default)
    {
        return await _paymentRepository.AnyAsync(
             x => x.BillId == billId && x.Status == PaymentStatus.PendingVerification,
             cancellationToken);
    }

    #endregion Public methods
}