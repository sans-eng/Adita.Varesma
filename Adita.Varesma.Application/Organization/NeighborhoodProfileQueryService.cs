using Adita.Varesma.Application.Abstractions.Organization;
using Microsoft.Extensions.Caching.Memory;

namespace Adita.Varesma.Application.Organization
{
    internal static class NeighborhoodProfileCacheKeys
    {
        public const string Current = "organization:neighborhood-profile";
    }

    public sealed class NeighborhoodProfileQueryService(
        INeighborhoodProfileRepository repository,
        IMemoryCache memoryCache) : INeighborhoodProfileQueryService
    {
        #region Constants
        private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(1);
        #endregion Constants

        #region Private Fields
        private readonly INeighborhoodProfileRepository _repository = repository;
        private readonly IMemoryCache _memoryCache = memoryCache;
        #endregion Private Fields

        #region Public Methods
        public async Task<NeighborhoodProfileDto?> GetAsync(CancellationToken cancellationToken = default)
        {
            if (_memoryCache.TryGetValue(NeighborhoodProfileCacheKeys.Current, out NeighborhoodProfileDto? cached)
                && cached is not null)
            {
                return cached;
            }

            var entity = await _repository.GetAsNoTrackingAsync(cancellationToken);
            if (entity is null)
            {
                return null;
            }

            var profile = new NeighborhoodProfileDto(
                entity.Code,
                entity.Name,
                entity.SecretariatAddress,
                entity.PhoneNumber,
                entity.Email,
                entity.LogoPath,
                entity.StampPath,
                entity.ModifiedOnUtc);

            _memoryCache.Set(
                NeighborhoodProfileCacheKeys.Current,
                profile,
                new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = CacheDuration
                });

            return profile;
        }

        public async Task<string?> GetNeighborhoodCodeAsync(CancellationToken cancellationToken = default)
        {
            var profile = await GetAsync(cancellationToken);
            return profile?.Code;
        }
        #endregion Public Methods
    }
}
