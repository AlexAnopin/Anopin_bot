using Anopin.TelegramBot.Bot.Messaging;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Controllers;

/// <summary>
/// Приём webhook от MAX (<see href="https://dev.max.ru/docs-api"/>). Нужен публичный HTTPS.
/// </summary>
[ApiController]
[Route("api/max")]
public sealed class MaxWebhookController(MaxInboundCoordinator coordinator) : ControllerBase
{
    [HttpPost("webhook")]
    public async Task<IActionResult> PostAsync(CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body);
        var json = await reader.ReadToEndAsync(cancellationToken);
        await coordinator.HandleUpdateJsonAsync(json, cancellationToken);
        return Ok();
    }
}
