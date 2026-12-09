using Adita.Varesma.Application.Abstractions;

namespace Adita.Varesma.Application.Operations.Patrols;

public interface IPatrolQueryService
{
    #region Methods

    Task<PagedResult<PatrolScheduleListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default);

    Task<PatrolScheduleDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsOnDateAsync(DateOnly patrolDate, CancellationToken cancellationToken = default);

    #endregion Methods
}