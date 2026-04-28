using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Messaging;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Bot.Factories;

public class ChatListenerFactory : IChatListenerFactory
{
    private readonly Dictionary<MessengerPipelineKey, IChatCustomPipeline> _listeners = new(128);

    public void SetListener(MessengerPlatform platform, long messengerChatId,
        IChatCustomPipeline chatCustomPipeline) =>
        _listeners[new MessengerPipelineKey(platform, messengerChatId)] = chatCustomPipeline;

    public void ClearListener(MessengerPlatform platform, long messengerChatId) =>
        _listeners.Remove(new MessengerPipelineKey(platform, messengerChatId));

    public IChatCustomPipeline? GetListener(MessengerPlatform platform, long messengerChatId) =>
        _listeners.GetValueOrDefault(new MessengerPipelineKey(platform, messengerChatId));
}
