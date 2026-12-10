using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Community.Events;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Events;

namespace Adita.Varesma.Application.Community.Events
{
    public class CommunityEventQueryService(IRepository<CommunityEvent> repository) : ICommunityEventQueryService
    {
        #region Private fields
        private readonly IRepository<CommunityEvent> _repository = repository;
        #endregion Private fields

        #region Public methods
        public async Task<CommunityEventDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var foundItem = await _repository.GetByIdAsync(id, cancellationToken);
            if (foundItem is not null)
            {
                return new CommunityEventDto(
                    foundItem.Id,
                    foundItem.Title,
                    foundItem.Description,
                    foundItem.Location,
                    foundItem.StartAtUtc,
                    foundItem.EndAtUtc,
                    foundItem.IsCancelled);
            }

            return default;
        }

        public async Task<PagedResult<CommunityEventDto>> GetPagedAsync(
            CommunityEventQueryFilter filter,
            CancellationToken cancellationToken = default)
        {
            var predicate = PredicateBuilder.True<CommunityEvent>();

            if (!string.IsNullOrWhiteSpace(filter.Title))
            {
                var titleTerm = filter.Title.Trim();
                predicate = predicate.And(x => x.Title.Contains(titleTerm));
            }

            if (!string.IsNullOrWhiteSpace(filter.Location))
            {
                var locationTerm = filter.Location.Trim();
                predicate = predicate.And(x => x.Location.Contains(locationTerm));
            }

            if (filter.StartAtUtc.HasValue)
            {
                predicate = predicate.And(x => x.StartAtUtc >= filter.StartAtUtc.Value);
            }

            if (filter.EndAtUtc.HasValue)
            {
                predicate = predicate.And(x => x.EndAtUtc <= filter.EndAtUtc.Value);
            }

            if (filter.IsCanceled.HasValue)
            {
                predicate = predicate.And(x => x.IsCancelled == filter.IsCanceled.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var searchTerm = filter.Search.Trim();
                predicate = predicate.And(x =>
                    x.Title.Contains(searchTerm) ||
                    x.Location.Contains(searchTerm));
            }

            return await _repository.GetPagedAsync(
                page: filter.Page,
                pageSize: filter.PageSize,
                selector: x => new CommunityEventDto(
                    x.Id,
                    x.Title,
                    x.Description,
                    x.Location,
                    x.StartAtUtc,
                    x.EndAtUtc,
                    x.IsCancelled),
                predicate: predicate,
                orderBy: q => q.OrderByDescending(x => x.StartAtUtc),
                cancellationToken: cancellationToken);
        }
        #endregion Public methods
    }
}