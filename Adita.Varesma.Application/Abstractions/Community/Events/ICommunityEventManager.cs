using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Community.Events;
using MediatR;

namespace Adita.Varesma.Application.Abstractions.Community.Events
{
    public interface ICommunityEventManager
    {
        #region Methods
        Task<Outcome<Guid, CommunityEventError>> CreateAsync(
        string title,
        string description,
        string location,
        DateTime startAtUtc,
        DateTime? endAtUtc,
        CancellationToken cancellationToken = default);

        Task<Outcome<Unit, CommunityEventError>> RescheduleAsync(
            Guid id,
            string location,
            DateTime startAtUtc,
            DateTime? endAtUtc,
            CancellationToken cancellationToken = default);

        Task<Outcome<Unit, CommunityEventError>> CancelAsync(Guid id, CancellationToken cancellationToken = default);
        #endregion Methods
    }
}
