using Adita.Varesma.Application.Notifications.Subscriptions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Adita.Varesma.Controllers;

[Route("push")]
public class PushController(ISender sender) : Controller
{
    #region Public Methods

    [HttpGet("public-key")]
    public async Task<IActionResult> PublicKey(CancellationToken cancellationToken)
    {
        var key = await sender.Send(new GetPushPublicKeyQuery(), cancellationToken);
        return string.IsNullOrEmpty(key) ? NotFound() : Ok(new { publicKey = key });
    }

    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe([FromBody] PushSubscriptionRequest request, CancellationToken cancellationToken)
    {
        await sender.Send(
            new SubscribePushCommand(request.Endpoint, request.P256dh, request.Auth, Request.Headers.UserAgent.ToString()),
            cancellationToken);
        return NoContent();
    }

    [HttpPost("unsubscribe")]
    public async Task<IActionResult> Unsubscribe([FromBody] PushUnsubscribeRequest request, CancellationToken cancellationToken)
    {
        await sender.Send(new UnsubscribePushCommand(request.Endpoint), cancellationToken);
        return NoContent();
    }

    #endregion Public Methods
}

public sealed record PushSubscriptionRequest(string Endpoint, string P256dh, string Auth);

public sealed record PushUnsubscribeRequest(string Endpoint);
