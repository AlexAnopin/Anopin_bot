using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Bot.Messaging;

/// <summary>
/// Отправка сообщений и ответов на callback для конкретной платформы.
/// </summary>
public interface IMessengerTransport
{
    MessengerPlatform Platform { get; }

    Task SendMessageAsync(long messengerChatId, string text, BotKeyboard? keyboard, BotParseMode parseMode,
        CancellationToken cancellationToken = default);

    Task EditMessageTextAsync(long messengerChatId, int messageId, string text, BotKeyboard? keyboard,
        BotParseMode parseMode, CancellationToken cancellationToken = default);

    Task DeleteMessageAsync(long messengerChatId, int messageId, CancellationToken cancellationToken = default);

    Task AnswerCallbackQueryAsync(string callbackQueryId, CancellationToken cancellationToken = default);
}
