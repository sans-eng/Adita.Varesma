using Adita.Varesma.Application.Organization;

namespace Adita.Varesma.Application.Abstractions.Organization
{
    public interface INeighborhoodProfileQueryService
    {
        #region Methods
        Task<NeighborhoodProfileDto?> GetAsync(CancellationToken cancellationToken = default);
        Task<string?> GetNeighborhoodCodeAsync(CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
