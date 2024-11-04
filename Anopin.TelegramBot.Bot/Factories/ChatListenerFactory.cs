using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Services.Interfaces;

namespace Anopin.TelegramBot.Bot.Factories;

public class ChatListenerFactory : IChatListenerFactory
{
    private readonly Dictionary<long, IChatCustomPipeline> _listeners = new(128);

    public void SetListener(long chatId, IChatCustomPipeline chatCustomPipeline) =>
        _listeners[chatId] = chatCustomPipeline;

    public void ClearListener(long chatId) =>
        _listeners.Remove(chatId);

    public IChatCustomPipeline? GetListener(long chatId) =>
        _listeners.GetValueOrDefault(chatId);
}