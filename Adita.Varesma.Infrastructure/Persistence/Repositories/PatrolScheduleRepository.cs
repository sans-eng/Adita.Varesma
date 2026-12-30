using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Adita.Varesma.Domain.Operations.Patrols;
using Microsoft.EntityFrameworkCore;

namespace Adita.Varesma.Infrastructure.Persistence.Repositories;

public sealed class PatrolScheduleRepository(AppDbContext context) : EfRepository<PatrolSchedule>(context), IPatrolScheduleRepository
{
    #region Public Methods

    public Task<PatrolSchedule?> GetWithMembersByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Set.Include(x => x.Members).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    #endregion Public Methods
}
