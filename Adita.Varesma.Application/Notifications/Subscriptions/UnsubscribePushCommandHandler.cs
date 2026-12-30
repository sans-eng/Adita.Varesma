using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Notifications;
using MediatR;

namespace Adita.Varesma.Application.Notifications.Subscriptions;

public sealed class UnsubscribePushCommandHandler(
    IRepository<WebPushSubscription> repository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<UnsubscribePushCommand, Unit>
{
    #region Public Methods

    public async Task<Unit> Handle(UnsubscribePushCommand request, CancellationToken cancellationToken)
    {
        var endpoint = request.Endpoint.Trim();
        var userId = currentUser.UserId;

        // Hanya boleh menghapus subscription milik user yang sedang login.
        var existing = (await repository.GetPagedAsync(
            1,
            1,
            x => x,
            x => x.Endpoint == endpoint && x.UserId == userId,
            cancellationToken: cancellationToken)).Items.FirstOrDefault();

        if (existing is not null)
        {
            repository.Remove(existing);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Unit.Value;
    }

    #endregion Public Methods
}
