using Anopin.TelegramBot.Models;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Services.Interfaces;

public interface IChatCustomPipeline
{
    Task<CustomPipelineResult> ExecutePipeline(Message message, CancellationToken cancellationToken);
}