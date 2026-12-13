using Adita.Varesma.Application.Operations.Patrols;

namespace Adita.Varesma.Application.Abstractions.Operations.Patrols;

public interface IPatrolQueryService
{
    #region Methods

    Task<PagedResult<PatrolScheduleListItemDto>> GetPagedAsync(
        PatrolScheduleQueryFilter filter,
        CancellationToken cancellationToken = default);

    Task<PatrolScheduleDetailDto?> GetDetailByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsOnDateAsync(
        DateOnly patrolDate,
        CancellationToken cancellationToken = default);

    #endregion Methods
}