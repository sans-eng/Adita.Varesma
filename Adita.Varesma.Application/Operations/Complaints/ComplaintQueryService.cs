using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Operations.Complaints;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Households;
using Adita.Varesma.Domain.Operations.Complaints;

namespace Adita.Varesma.Application.Operations.Complaints;

public class ComplaintQueryService(
    IRepository<Complaint> complaintRepository,
    IRepository<Resident> residentRepository,
    IRepository<Household> householdRepository) : IComplaintQueryService
{
    #region Private fields

    private readonly IRepository<Complaint> _complaintRepository = complaintRepository;
    private readonly IRepository<Resident> _residentRepository = residentRepository;
    private readonly IRepository<Household> _householdRepository = householdRepository;

    #endregion Private fields

    #region Public methods

    public async Task<PagedResult<ComplaintListItemDto>> GetPagedAsync(
        ComplaintQueryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.True<Complaint>();

        if (filter.ResidentId.HasValue)
        {
            predicate = predicate.And(x => x.ResidentId == filter.ResidentId.Value);
        }

        if (filter.Category.HasValue)
        {
            predicate = predicate.And(x => x.Category == filter.Category.Value);
        }

        if (filter.Status.HasValue)
        {
            predicate = predicate.And(x => x.Status == filter.Status.Value);
        }

        if (filter.CreatedFromUtc.HasValue)
        {
            predicate = predicate.And(x => x.CreatedAtUtc >= filter.CreatedFromUtc.Value);
        }

        if (filter.CreatedToUtc.HasValue)
        {
            predicate = predicate.And(x => x.CreatedAtUtc <= filter.CreatedToUtc.Value);
        }

        if (filter.HasPhoto.HasValue)
        {
            predicate = filter.HasPhoto.Value
                ? predicate.And(x => x.PhotoPath != null)
                : predicate.And(x => x.PhotoPath == null);
        }

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            var titleTerm = filter.Title.Trim();
            predicate = predicate.And(x => x.Title.Contains(titleTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.LocationNote))
        {
            var locationTerm = filter.LocationNote.Trim();
            predicate = predicate.And(x =>
                x.LocationNote != null && x.LocationNote.Contains(locationTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            predicate = predicate.And(x =>
                x.Title.Contains(searchTerm) ||
                x.Description.Contains(searchTerm) ||
                (x.LocationNote != null && x.LocationNote.Contains(searchTerm)));
        }

        var pagedComplaints = await _complaintRepository.GetPagedAsync(
            page: filter.Page,
            pageSize: filter.PageSize,
            selector: x => new
            {
                x.Id,
                x.ResidentId,
                x.Category,
                x.Title,
                x.Status,
                x.CreatedAtUtc
            },
            predicate: predicate,
            orderBy: q => q.OrderByDescending(x => x.CreatedAtUtc),
            cancellationToken: cancellationToken);

        var residentIds = pagedComplaints.Items
            .Select(x => x.ResidentId)
            .Distinct()
            .ToList();

        var residents = residentIds.Count == 0
            ? []
            : (await _residentRepository.GetPagedAsync(
                page: 1,
                pageSize: residentIds.Count,
                selector: r => new
                {
                    r.Id,
                    r.FullName,
                    r.HouseholdId
                },
                predicate: r => residentIds.Contains(r.Id),
                cancellationToken: cancellationToken)).Items;

        var residentMap = residents.ToDictionary(r => r.Id);

        var householdIds = residents
            .Where(r => r.HouseholdId.HasValue)
            .Select(r => r.HouseholdId!.Value)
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

        var items = pagedComplaints.Items
            .Select(x =>
            {
                residentMap.TryGetValue(x.ResidentId, out var resident);
                var houseNumber = resident?.HouseholdId is Guid householdId
                    ? houseNumberMap.GetValueOrDefault(householdId, "-")
                    : "-";

                return new ComplaintListItemDto(
                    x.Id,
                    resident?.FullName ?? "-",
                    houseNumber,
                    x.Category,
                    x.Title,
                    x.Status,
                    x.CreatedAtUtc);
            })
            .ToList();

        return new PagedResult<ComplaintListItemDto>(
            items,
            pagedComplaints.TotalCount,
            pagedComplaints.Page,
            pagedComplaints.PageSize);
    }

    public async Task<ComplaintDetailDto?> GetDetailByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var complaintResult = await _complaintRepository.GetPagedAsync(
            page: 1,
            pageSize: 1,
            selector: x => new
            {
                x.Id,
                x.ResidentId,
                x.Category,
                x.Title,
                x.Description,
                x.LocationNote,
                x.PhotoPath,
                x.Status,
                x.AdminResponse,
                x.CreatedAtUtc,
                x.ResolvedAtUtc
            },
            predicate: x => x.Id == id,
            cancellationToken: cancellationToken);

        var complaint = complaintResult.Items.FirstOrDefault();
        if (complaint is null)
        {
            return null;
        }

        var residentResult = await _residentRepository.GetPagedAsync(
            page: 1,
            pageSize: 1,
            selector: r => new
            {
                r.FullName,
                r.HouseholdId
            },
            predicate: r => r.Id == complaint.ResidentId,
            cancellationToken: cancellationToken);

        var resident = residentResult.Items.FirstOrDefault();
        var houseNumber = "-";

        if (resident?.HouseholdId is Guid householdId)
        {
            var householdResult = await _householdRepository.GetPagedAsync(
                page: 1,
                pageSize: 1,
                selector: h => h.HouseNumber,
                predicate: h => h.Id == householdId,
                cancellationToken: cancellationToken);

            houseNumber = householdResult.Items.FirstOrDefault() ?? "-";
        }

        return new ComplaintDetailDto(
            complaint.Id,
            complaint.ResidentId,
            resident?.FullName ?? "-",
            houseNumber,
            complaint.Category,
            complaint.Title,
            complaint.Description,
            complaint.LocationNote,
            complaint.PhotoPath,
            complaint.Status,
            complaint.AdminResponse,
            complaint.CreatedAtUtc,
            complaint.ResolvedAtUtc);
    }

    #endregion Public methods
}