namespace Adita.Varesma.Application.Abstractions.Notifications;

public sealed record PushNotificationMessage(
    string Title,
    string Body,
    string? Url = null,
    string? Tag = null);