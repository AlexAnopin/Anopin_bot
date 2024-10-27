using Anopin.TelegramBot.Bot.Models;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Services.Interfaces;

public interface IChatCustomPipeline
{
    Task<CustomPipelineResult> ExecutePipeline(Message message, CancellationToken cancellationToken);
}