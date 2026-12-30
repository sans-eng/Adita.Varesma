using Adita.Varesma.Application.Abstractions.Organization;
using Adita.Varesma.Domain.Organization;
using Microsoft.EntityFrameworkCore;

namespace Adita.Varesma.Infrastructure.Persistence.Repositories;

public sealed class NeighborhoodProfileRepository(AppDbContext context) : INeighborhoodProfileRepository
{
    #region Public Methods

    public Task<NeighborhoodProfile?> GetAsync(CancellationToken cancellationToken = default) =>
        context.NeighborhoodProfiles.FirstOrDefaultAsync(x => x.Id == NeighborhoodProfile.SingletonId, cancellationToken);

    public Task<NeighborhoodProfile?> GetAsNoTrackingAsync(CancellationToken cancellationToken = default) =>
        context.NeighborhoodProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == NeighborhoodProfile.SingletonId, cancellationToken);

    public void Add(NeighborhoodProfile profile) => context.NeighborhoodProfiles.Add(profile);

    public void Update(NeighborhoodProfile profile) => context.NeighborhoodProfiles.Update(profile);

    #endregion Public Methods
}
