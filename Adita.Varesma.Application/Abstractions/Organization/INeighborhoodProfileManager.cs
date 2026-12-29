using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Organization;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Organization
{
    public interface INeighborhoodProfileManager
    {
        #region Methods
        Task<Outcome<Unit, NeighborhoodProfileError>> CreateAsync(
            string rtRwCode,
            string neighborhoodName,
            string secretariatAddress,
            string? phoneNumber,
            string? email,
            CancellationToken cancellationToken = default);
        Task<Outcome<Unit, NeighborhoodProfileError>> UpdateProfileAsync(
            string rtRwCode,
            string neighborhoodName,
            string secretariatAddress,
            string? phoneNumber,
            string? email,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, NeighborhoodProfileError>> UpdateBrandingAsync(
             string? logoPath,
             string? stampPath,
             CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
