using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Events;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Community.Events
{
    public interface ICommunityEventManager
    {
        #region Methods
        Task<Outcome<Guid, CommunityEventEventError>> CreateAsync(
        string title,
        string description,
        string location,
        DateTime startAtUtc,
        DateTime? endAtUtc,
        CancellationToken cancellationToken = default);

        Task<Outcome<Unit, CommunityEventEventError>> RescheduleAsync(
            Guid id,
            string location,
            DateTime startAtUtc,
            DateTime? endAtUtc,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, CommunityEventEventError>> CancelAsync(Guid id, CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
