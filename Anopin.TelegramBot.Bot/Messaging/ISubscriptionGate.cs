using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Bot.Messaging;

/// <summary>
/// Проверка подписки на канал / сообщество (платформенная).
/// </summary>
public interface ISubscriptionGate
{
    Task<bool> IsChannelSubscriberAsync(MessengerPlatform platform, long messengerChatId,
        CancellationToken cancellationToken = default);
}
