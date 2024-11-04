using Anopin.TelegramBot.Bot.Services.Interfaces;

namespace Anopin.TelegramBot.Bot.Factories.Interfaces;

public interface IChatListenerFactory
{
    void SetListener(long chatId, IChatCustomPipeline chatCustomPipeline);

    void ClearListener(long chatId);
    
    IChatCustomPipeline? GetListener(long chatId);
}