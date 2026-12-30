using Adita.Varesma.Domain.Notifications;
using FluentValidation;

namespace Adita.Varesma.Application.Notifications.Subscriptions;

public sealed class SubscribePushCommandValidator : AbstractValidator<SubscribePushCommand>
{
    #region Constructors

    public SubscribePushCommandValidator()
    {
        RuleFor(x => x.Endpoint)
            .NotEmpty()
            .MaximumLength(WebPushSubscription.MaxEndpointLength)
            .Must(e => Uri.TryCreate(e, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps)
            .WithMessage("Endpoint must be an absolute HTTPS URL.");

        RuleFor(x => x.P256dh).NotEmpty().MaximumLength(WebPushSubscription.MaxKeyLength);
        RuleFor(x => x.Auth).NotEmpty().MaximumLength(WebPushSubscription.MaxKeyLength);
    }

    #endregion Constructors
}
