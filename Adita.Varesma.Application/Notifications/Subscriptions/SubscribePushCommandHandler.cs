using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Notifications;
using MediatR;

namespace Adita.Varesma.Application.Notifications.Subscriptions;

public sealed class SubscribePushCommandHandler(
    IRepository<WebPushSubscription> repository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<SubscribePushCommand, Unit>
{
    #region Public Methods

    public async Task<Unit> Handle(SubscribePushCommand request, CancellationToken cancellationToken)
    {
        var endpoint = request.Endpoint.Trim();

        var existing = (await repository.GetPagedAsync(
            1,
            1,
            x => x,
            x => x.Endpoint == endpoint,
            cancellationToken: cancellationToken)).Items.FirstOrDefault();

        if (existing is null)
        {
            repository.Add(new WebPushSubscription(
                currentUser.UserId,
                endpoint,
                request.P256dh,
                request.Auth,
                request.UserAgent));
        }
        else
        {
            existing.Refresh(currentUser.UserId, endpoint, request.P256dh, request.Auth, request.UserAgent);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    #endregion Public Methods
}
