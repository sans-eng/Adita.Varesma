using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Domain.Abstractions;

namespace Adita.Varesma.Application.Common.Notifications;

internal abstract class TargetedNotificationHandler<TEvent>(IPushNotificationSender sender) : IDomainEventHandler<TEvent>
    where TEvent : IDomainEvent
{
    #region Public Methods

    public async Task HandleAsync(TEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var userIds = (await ResolveRecipientsAsync(domainEvent, cancellationToken)).Distinct().ToList();
        if (userIds.Count == 0)
            return;

        await sender.SendToUsersAsync(userIds, CreateMessage(domainEvent), cancellationToken);
    }

    #endregion Public Methods

    #region Protected Methods

    protected abstract Task<IReadOnlyList<Guid>> ResolveRecipientsAsync(TEvent domainEvent, CancellationToken cancellationToken);

    protected abstract PushNotificationMessage CreateMessage(TEvent domainEvent);

    #endregion Protected Methods
}
