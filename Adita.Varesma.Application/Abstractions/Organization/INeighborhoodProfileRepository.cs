using Adita.Varesma.Domain.Organization;

namespace Adita.Varesma.Application.Abstractions.Organization
{
    public interface INeighborhoodProfileRepository
    {
        #region Methods
        Task<NeighborhoodProfile?> GetAsync(CancellationToken cancellationToken = default);
        Task<NeighborhoodProfile?> GetAsNoTrackingAsync(CancellationToken cancellationToken = default);
        void Add(NeighborhoodProfile profile);
        void Update(NeighborhoodProfile profile);
        #endregion Methods
    }
}
