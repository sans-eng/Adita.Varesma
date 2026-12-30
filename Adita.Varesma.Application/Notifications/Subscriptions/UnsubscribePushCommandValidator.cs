using Adita.Varesma.Domain.Notifications;
using FluentValidation;

namespace Adita.Varesma.Application.Notifications.Subscriptions;

public sealed class UnsubscribePushCommandValidator : AbstractValidator<UnsubscribePushCommand>
{
    #region Constructors

    public UnsubscribePushCommandValidator()
    {
        RuleFor(x => x.Endpoint).NotEmpty().MaximumLength(WebPushSubscription.MaxEndpointLength);
    }

    #endregion Constructors
}
