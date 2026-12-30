using MediatR;

namespace Adita.Varesma.Application.Notifications.Subscriptions;

public sealed record UnsubscribePushCommand(string Endpoint) : IRequest<Unit>;
