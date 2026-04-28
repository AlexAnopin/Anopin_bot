namespace Anopin.TelegramBot.Bot.Messaging;

/// <summary>
/// Контекст обработки одного апдейта: транспорт отправки и проверка подписки.
/// </summary>
public sealed class MessengerDispatchContext(IMessengerTransport transport, ISubscriptionGate subscriptionGate)
{
    public IMessengerTransport Transport { get; } = transport;
    public ISubscriptionGate SubscriptionGate { get; } = subscriptionGate;
}
