using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Announcements;

namespace Adita.Varesma.Application.Community.Announcements
{
    public class AnnouncementQueryService(IRepository<Announcement> repository) : IAnnouncementQueryService
    {
        #region Private fields
        private readonly IRepository<Announcement> _repository = repository;
        #endregion Private fields

        #region Public methods
        public async Task<AnnouncementDetailDto?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var foundItem = await _repository.GetByIdAsync(id, cancellationToken);
            if (foundItem is not null)
            {
                return new AnnouncementDetailDto(
                    foundItem.Id,
                    foundItem.Title,
                    foundItem.Content,
                    foundItem.Category,
                    foundItem.IsPinned,
                    foundItem.AttachmentPath,
                    foundItem.PublishedByUserId,
                    foundItem.PublishedAtUtc);
            }

            return default;
        }

        public async Task<PagedResult<AnnouncementListItemDto>> GetPagedAsync(
            AnnouncementQueryFilter filter,
            CancellationToken cancellationToken = default)
        {
            var predicate = PredicateBuilder.True<Announcement>();

            if (filter.Category.HasValue)
            {
                predicate = predicate.And(x => x.Category == filter.Category.Value);
            }

            if (filter.IsPinned.HasValue)
            {
                predicate = predicate.And(x => x.IsPinned == filter.IsPinned.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Title))
            {
                var titleTerm = filter.Title.Trim();
                predicate = predicate.And(x => x.Title.Contains(titleTerm));
            }

            if (filter.PublishedFromUtc.HasValue)
            {
                predicate = predicate.And(x => x.PublishedAtUtc >= filter.PublishedFromUtc.Value);
            }

            if (filter.PublishedToUtc.HasValue)
            {
                predicate = predicate.And(x => x.PublishedAtUtc <= filter.PublishedToUtc.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var searchTerm = filter.Search.Trim();
                predicate = predicate.And(x => x.Title.Contains(searchTerm) || x.Content.Contains(searchTerm));
            }

            return await _repository.GetPagedAsync(
                page: filter.Page,
                pageSize: filter.PageSize,
                selector: x => new AnnouncementListItemDto(
                    x.Id,
                    x.Title,
                    x.Category,
                    x.IsPinned,
                    x.AttachmentPath,
                    x.PublishedAtUtc),
                predicate: predicate,
                orderBy: q => q.OrderByDescending(x => x.IsPinned).ThenByDescending(x => x.PublishedAtUtc),
                cancellationToken: cancellationToken);
        }
        #endregion Public methods
    }
}