using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Bot.Factories.Interfaces;

public interface IChatListenerFactory
{
    void SetListener(MessengerPlatform platform, long messengerChatId, IChatCustomPipeline chatCustomPipeline);

    void ClearListener(MessengerPlatform platform, long messengerChatId);

    IChatCustomPipeline? GetListener(MessengerPlatform platform, long messengerChatId);
}
