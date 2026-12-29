using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Domain.Abstractions;

namespace Adita.Varesma.Application.Common.Notifications;

internal abstract class BroadcastNotificationHandler<TEvent>(IPushNotificationSender sender) : IDomainEventHandler<TEvent>
    where TEvent : IDomainEvent
{
    #region Public Methods

    public Task HandleAsync(TEvent domainEvent, CancellationToken cancellationToken = default) =>
        sender.BroadcastAsync(CreateMessage(domainEvent), cancellationToken);

    #endregion Public Methods

    #region Protected Methods

    protected abstract PushNotificationMessage CreateMessage(TEvent domainEvent);

    #endregion Protected Methods
}
