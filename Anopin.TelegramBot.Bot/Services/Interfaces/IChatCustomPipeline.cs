using Anopin.TelegramBot.Bot.Models;
using Anopin.TelegramBot.Bot.Messaging;

namespace Anopin.TelegramBot.Bot.Services.Interfaces;

public interface IChatCustomPipeline
{
    Task<CustomPipelineResult> ExecutePipeline(MessengerInboundMessage message, CancellationToken cancellationToken);
}
