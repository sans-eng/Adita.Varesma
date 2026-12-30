using MediatR;

namespace Adita.Varesma.Application.Notifications.Subscriptions;

public sealed record SubscribePushCommand(
    string Endpoint,
    string P256dh,
    string Auth,
    string? UserAgent = null) : IRequest<Unit>;
