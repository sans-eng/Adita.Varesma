using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Operations.Patrols;

namespace Adita.Varesma.Application.Abstractions.Operations.Patrols;

public interface IPatrolScheduleRepository : IRepository<PatrolSchedule>
{
    #region Methods

    Task<PatrolSchedule?> GetWithMembersByIdAsync(Guid id, CancellationToken cancellationToken = default);

    #endregion Methods
}