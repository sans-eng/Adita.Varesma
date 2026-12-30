using Adita.Varesma.Application.Abstractions.Notifications;
using MediatR;

namespace Adita.Varesma.Application.Notifications.Subscriptions;

public sealed record GetPushPublicKeyQuery : IRequest<string?>;

public sealed class GetPushPublicKeyQueryHandler(IPushPublicKeyProvider provider)
    : IRequestHandler<GetPushPublicKeyQuery, string?>
{
    #region Public Methods

    public Task<string?> Handle(GetPushPublicKeyQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(provider.PublicKey);

    #endregion Public Methods
}
