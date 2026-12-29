using Adita.Varesma.Application.Abstractions.Organization;
using Microsoft.Extensions.Caching.Memory;

namespace Adita.Varesma.Application.Organization
{
    public sealed class NeighborhoodProfileCacheInvalidator(
         IMemoryCache memoryCache) : INeighborhoodProfileCacheInvalidator
    {
        #region Private Fields
        private readonly IMemoryCache _memoryCache = memoryCache;
        #endregion Private Fields

        #region Public Methods
        public void Invalidate()
            => _memoryCache.Remove(NeighborhoodProfileCacheKeys.Current);
        #endregion Public Methods
    }
}
