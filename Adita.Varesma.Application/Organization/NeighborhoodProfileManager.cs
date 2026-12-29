using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Organization;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Organization;
using MediatR;

namespace Adita.Varesma.Application.Organization
{
    public sealed class NeighborhoodProfileManager(
     INeighborhoodProfileRepository repository,
     IUnitOfWork unitOfWork,
     INeighborhoodProfileCacheInvalidator cacheInvalidator) : INeighborhoodProfileManager
    {
        #region Private Fields
        private readonly INeighborhoodProfileRepository _repository = repository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly INeighborhoodProfileCacheInvalidator _cacheInvalidator = cacheInvalidator;
        #endregion Private Fields

        #region Public Methods
        public async Task<Outcome<Unit, NeighborhoodProfileError>> CreateAsync(
            string rtRwCode,
            string neighborhoodName,
            string secretariatAddress,
            string? phoneNumber,
            string? email,
            CancellationToken cancellationToken = default)
        {
            var existing = await _repository.GetAsNoTrackingAsync(cancellationToken);
            if (existing is not null)
            {
                return new NeighboorhoodAlreadyExistError();
            }

            var profile = NeighborhoodProfile.Create(
                rtRwCode,
                neighborhoodName,
                secretariatAddress,
                phoneNumber,
                email);

            _repository.Add(profile);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            _cacheInvalidator.Invalidate();

            return Unit.Value;
        }
        public async Task<Outcome<Unit, NeighborhoodProfileError>> UpdateProfileAsync(
            string rtRwCode,
            string neighborhoodName,
            string secretariatAddress,
            string? phoneNumber,
            string? email,
            CancellationToken cancellationToken = default)
        {
            var profile = await _repository.GetAsync(cancellationToken);
            if (profile is null)
            {
                return new NeighborhoodProfileNotFoundError();
            }

            profile.UpdateProfile(
                rtRwCode,
                neighborhoodName,
                secretariatAddress,
                phoneNumber,
                email);

            _repository.Update(profile);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            _cacheInvalidator.Invalidate();

            return Unit.Value;
        }

        public async Task<Outcome<Unit, NeighborhoodProfileError>> UpdateBrandingAsync(
            string? logoPath,
            string? stampPath,
            CancellationToken cancellationToken = default)
        {
            var profile = await _repository.GetAsync(cancellationToken);
            if (profile is null)
            {
                return new NeighborhoodProfileNotFoundError();
            }

            profile.UpdateBranding(logoPath, stampPath);

            _repository.Update(profile);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            _cacheInvalidator.Invalidate();

            return Unit.Value;
        }
        #endregion Public Methods
    }
}
